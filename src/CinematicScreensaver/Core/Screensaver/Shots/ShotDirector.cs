using System;
using System.Collections.Generic;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Decides what the screensaver shows next: it draws a shot type by the user's weights among the types that are
    /// enabled and currently possible, and lets that type's factory create the shot.
    /// </summary>
    /// <remarks>
    /// Each factory may scale its type's weight for the moment (<see cref="IShotFactory.GetWeightFactor"/>). The type
    /// shown last counts less in the next draw (<see cref="RepeatWeightFactor"/>): long runs of one type, though fair,
    /// look like a fault.
    /// </remarks>
    public sealed class ShotDirector
    {
        /// <summary>
        /// The factor on the weight of the shot type shown last when the next shot is drawn: half as likely, so runs of
        /// one type get rarer while it can still follow itself, e.g. when it is the only one enabled.
        /// </summary>
        public const float RepeatWeightFactor = 0.5f;

        private readonly Dictionary<ShotType, IShotFactory> m_Factories = new Dictionary<ShotType, IShotFactory>();
        private readonly List<ShotTypeSetting> m_Candidates = new List<ShotTypeSetting>();
        private readonly List<double> m_CandidateWeights = new List<double>();
        private readonly List<double> m_RunningTotals = new List<double>();
        private readonly IRandomSource m_Random;
        private ShotType? m_LastType;

        /// <summary>
        /// Creates a director.
        /// </summary>
        /// <param name="factories">One factory per shot type that can be shown. Types without one are skipped.</param>
        /// <param name="random">The random source for choosing the shot type.</param>
        /// <exception cref="ArgumentException">Thrown if two factories create the same shot type.</exception>
        public ShotDirector(IEnumerable<IShotFactory> factories, IRandomSource random)
        {
            if (factories == null)
            {
                throw new ArgumentNullException(nameof(factories));
            }

            m_Random = random ?? throw new ArgumentNullException(nameof(random));
            foreach (IShotFactory factory in factories)
            {
                if (m_Factories.ContainsKey(factory.Type))
                {
                    throw new ArgumentException($"More than one factory creates shots of type {factory.Type}.", nameof(factories));
                }

                m_Factories.Add(factory.Type, factory);
            }
        }

        /// <summary>
        /// Creates the next shot.
        /// </summary>
        /// <remarks>
        /// If the drawn type fails to create a shot, the remaining types are tried, so a single unlucky pick does not
        /// end the screensaver.
        /// </remarks>
        /// <param name="settings">The user's configuration of all shot types.</param>
        /// <param name="request">
        /// The length of the shot and the camera it is shown with. The speed range of the drawn shot type is added.
        /// </param>
        /// <param name="shot">The new shot.</param>
        /// <param name="type">The type of the new shot.</param>
        /// <returns><c>false</c> if no enabled shot type can currently create a shot.</returns>
        public bool TryCreateNextShot(
            IReadOnlyList<ShotTypeSetting> settings, in ShotRequest request, out IShot? shot, out ShotType type)
        {
            CollectCandidates(settings, request);
            while (m_Candidates.Count > 0)
            {
                UpdateRunningTotals();
                int index = WeightedSelection.SelectIndexFromRunningTotals(m_RunningTotals, m_Random.NextFraction());
                if (index < 0)
                {
                    break;
                }

                ShotTypeSetting candidate = m_Candidates[index];
                type = candidate.Type;
                ShotRequest typedRequest = candidate.HasSpeed ? request.WithSpeed(candidate.Speed) : request;
                if (m_Factories[type].TryCreate(typedRequest, out shot) && shot != null)
                {
                    m_LastType = type;
                    return true;
                }

                m_Candidates.RemoveAt(index);
                m_CandidateWeights.RemoveAt(index);
            }

            shot = null;
            type = default;
            return false;
        }

        private void CollectCandidates(IReadOnlyList<ShotTypeSetting> settings, in ShotRequest request)
        {
            m_Candidates.Clear();
            m_CandidateWeights.Clear();
            for (int i = 0; i < settings.Count; i++)
            {
                ShotTypeSetting setting = settings[i];
                if (!setting.IsSelectable
                    || !m_Factories.TryGetValue(setting.Type, out IShotFactory factory)
                    || !factory.IsAvailable(request))
                {
                    continue;
                }

                double weight = setting.Weight * (double)factory.GetWeightFactor(request);
                if (setting.Type == m_LastType)
                {
                    weight *= RepeatWeightFactor;
                }

                if (weight > 0d)
                {
                    m_Candidates.Add(setting);
                    m_CandidateWeights.Add(weight);
                }
            }
        }

        private void UpdateRunningTotals()
        {
            m_RunningTotals.Clear();
            double total = 0d;
            for (int i = 0; i < m_CandidateWeights.Count; i++)
            {
                total += m_CandidateWeights[i];
                m_RunningTotals.Add(total);
            }
        }
    }
}
