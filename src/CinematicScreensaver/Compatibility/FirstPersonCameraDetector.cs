using System;
using System.Linq.Expressions;
using System.Reflection;
using Unity.Entities;

namespace CinematicScreensaver.Compatibility
{
    /// <summary>
    /// Detects whether the optional mod "First Person Camera Continued" currently shows its first-person view.
    /// </summary>
    /// <remarks>
    /// <para>
    /// That mod turns off the game's depth of field in its view; the miniature look would bring the blur back, so it
    /// is suspended there. The mod offers no interface to other mods, so its state is read through reflection.
    /// </para>
    /// <para>
    /// The lookup runs once. If the mod is missing or its members have changed, the detector reports "not active",
    /// which only means the effect stays on in that mod's view.
    /// </para>
    /// </remarks>
    internal sealed class FirstPersonCameraDetector
    {
        private const string SystemTypeName = "FirstPersonCameraContinued.Systems.FirstPersonCameraSystem";
        private const string EntryInfoPropertyName = "EntryInfo";
        private const string ActivatedFieldName = "Activated";

        private readonly World m_World;
        private ComponentSystemBase? m_System;
        private Func<object, bool>? m_IsActivated;
        private bool m_IsLookupDone;

        /// <summary>
        /// Creates a detector that looks for the mod's system in the given world.
        /// </summary>
        /// <param name="world">The game's world.</param>
        public FirstPersonCameraDetector(World world)
        {
            m_World = world;
        }

        /// <summary>
        /// Returns whether the first-person view is currently active.
        /// </summary>
        /// <returns><c>true</c> if the mod is installed and shows its first-person view.</returns>
        public bool IsFirstPersonViewActive()
        {
            if (!m_IsLookupDone)
            {
                m_IsLookupDone = true;
                Lookup();
            }

            return m_System != null && m_IsActivated != null && m_IsActivated(m_System);
        }

        private void Lookup()
        {
            try
            {
                Type? systemType = FindLoadedType(SystemTypeName);
                if (systemType == null)
                {
                    // The mod is not installed.
                    return;
                }

                ComponentSystemBase? system = m_World.GetExistingSystemManaged(systemType);
                Func<object, bool>? isActivated = CompileActivatedGetter(systemType);
                if (system == null || isActivated == null)
                {
                    ModLog.Logger.Warn("First Person Camera Continued has changed; the miniature mode stays on in its view.");
                    return;
                }

                m_System = system;
                m_IsActivated = isActivated;
                ModLog.Logger.Info("First Person Camera Continued found; the miniature mode is suspended in its view.");
            }
            catch (Exception exception)
            {
                ModLog.Logger.Warn(
                    exception,
                    "Could not connect to First Person Camera Continued; the miniature mode stays on in its view.");
            }
        }

        /// <summary>
        /// Builds <c>system =&gt; system.EntryInfo != null &amp;&amp; system.EntryInfo.Activated</c> for the
        /// mod's types. A compiled delegate avoids boxing the result on every per-frame query.
        /// </summary>
        private static Func<object, bool>? CompileActivatedGetter(Type systemType)
        {
            const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;
            PropertyInfo? entryInfoProperty = systemType.GetProperty(EntryInfoPropertyName, PublicInstance);
            FieldInfo? activatedField = entryInfoProperty?.PropertyType.GetField(ActivatedFieldName, PublicInstance);
            if (entryInfoProperty == null || activatedField == null || activatedField.FieldType != typeof(bool) ||
                entryInfoProperty.PropertyType.IsValueType)
            {
                return null;
            }

            ParameterExpression system = Expression.Parameter(typeof(object), "system");
            ParameterExpression entryInfo = Expression.Variable(entryInfoProperty.PropertyType, "entryInfo");
            BlockExpression body = Expression.Block(
                new[] { entryInfo },
                Expression.Assign(entryInfo, Expression.Property(Expression.Convert(system, systemType), entryInfoProperty)),
                Expression.AndAlso(
                    Expression.NotEqual(entryInfo, Expression.Constant(null, entryInfoProperty.PropertyType)),
                    Expression.Field(entryInfo, activatedField)));

            return Expression.Lambda<Func<object, bool>>(body, system).Compile();
        }

        private static Type? FindLoadedType(string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type? type = assembly.GetType(fullName, throwOnError: false);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }
    }
}
