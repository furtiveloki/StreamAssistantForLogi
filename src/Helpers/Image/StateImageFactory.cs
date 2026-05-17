namespace Loupedeck.OBSStudioForLogiPlugin
{
    using System;
    using System.Collections.Concurrent;

    internal class StateImageFactory : IActionImageFactory<StateImageData>
    {
        private readonly Object locker;
        private readonly ConcurrentDictionary<String, BitmapImage> iconCache;

        public StateImageFactory()
        {
            this.locker = new Object();
            this.iconCache = new ConcurrentDictionary<String, BitmapImage>();
        }

        public IActionImageFactory<StateImageData> Create()
        {
            return new StateImageFactory();
        }

        private BitmapImage GetIcon(String iconPath)
        {
            return this.iconCache.GetOrAdd(iconPath, (key) =>
            {
                BitmapImage image = EmbeddedResources.ReadImage(iconPath);
                if (image == null)
                {
                    PluginLog.Warning($"Failed to load icon: '{iconPath}'");
                }
                return image;
            });
        }

        public BitmapImage DrawBitmapImage(StateImageData data, PluginImageSize imageSize)
        {
            lock (this.locker)
            {
                String iconPath = data.IsActive ? data.ActiveIconPath : data.InactiveIconPath;
                BitmapImage icon = this.GetIcon(iconPath);
                
                if (icon == null)
                {
                    using (var builder = new BitmapBuilder(imageSize))
                    {
                        builder.Clear(BitmapColor.Black);
                        return builder.ToImage();
                    }
                }
                
                return icon;
            }
        }
    }
}
