/**
 * Keeps the preloading images alive; an image object that is garbage collected may abort its download.
 */
const preloadedImages: HTMLImageElement[] = [];

/**
 * Starts loading the given images so they are cached before they are first displayed.
 *
 * The game draws tinted icons as a solid square masked by the icon image. Until the image has loaded, the whole
 * square is visible, which shows up as a brief white flash the first time an icon appears.
 */
export function preloadImages(...sources: string[]): void {
  for (const source of sources) {
    const image = new Image();
    image.src = source;
    preloadedImages.push(image);
  }
}
