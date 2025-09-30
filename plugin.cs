using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using MediaBrowser.Plugins.MediaBar.Configuration;

namespace MediaBrowser.Plugins.MediaBar
{
    /// <summary>
    /// Media Bar Plugin for Emby
    /// </summary>
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        /// <summary>
        /// Plugin ID - using the same GUID as the Jellyfin version for compatibility
        /// </summary>
        public override Guid Id => new Guid("08f615ea-2107-4f04-89cc-091035f54448");

        /// <summary>
        /// Plugin Name
        /// </summary>
        public override string Name => "Media Bar";

        /// <summary>
        /// Plugin Description
        /// </summary>
        public override string Description => "A Featured Content Bar to show off your media collection";

        /// <summary>
        /// Plugin Instance - singleton pattern
        /// </summary>
        public static Plugin Instance { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer) 
            : base(applicationPaths, xmlSerializer)
        {
            Instance = this;
        }

        /// <summary>
        /// Updates the configuration
        /// </summary>
        public override void UpdateConfiguration(BasePluginConfiguration configuration)
        {
            if (configuration is PluginConfiguration config)
            {
                // Handle string to enum conversion if needed
                if (config.Enabled.ToString() == "Enabled")
                {
                    config.Enabled = MediaBarState.Enabled;
                }
                else if (config.Enabled.ToString() == "Disabled")
                {
                    config.Enabled = MediaBarState.Disabled;
                }
            }
            
            base.UpdateConfiguration(configuration);
        }

        /// <summary>
        /// Get plugin pages
        /// </summary>
        public IEnumerable<PluginPageInfo> GetPages()
        {
            string prefix = GetType().Namespace;

            // Configuration page
            yield return new PluginPageInfo
            {
                Name = "MediaBarConfig",
                EmbeddedResourcePath = $"{prefix}.Configuration.config.html"
            };

            // CSS file
            yield return new PluginPageInfo
            {
                Name = "MediaBarCSS",
                EmbeddedResourcePath = $"{prefix}.slideshowpure.css"
            };

            // JavaScript file
            yield return new PluginPageInfo
            {
                Name = "MediaBarJS",
                EmbeddedResourcePath = $"{prefix}.slideshowpure.js"
            };

            // Injection script that loads on all pages
            yield return new PluginPageInfo
            {
                Name = "MediaBarInjector",
                EmbeddedResourcePath = $"{prefix}.injector.html"
            };
        }
    }
}