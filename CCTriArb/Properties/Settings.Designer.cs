namespace CCTriArb.Properties {
    using System;

    // Minimal strongly-typed settings replacement for projects where
    // the auto-generated Settings.Designer.cs is missing or not available.
    // Provides a Default singleton with commonly used string settings.
    internal sealed partial class Settings : System.Configuration.ApplicationSettingsBase
    {
        private static readonly Settings defaultInstance = ((Settings)(Synchronized(new Settings())));

        public static Settings Default
        {
            get
            {
                return defaultInstance;
            }
        }

        [System.Configuration.UserScopedSetting()]
        [System.Diagnostics.DebuggerNonUserCodeAttribute()]
        [System.Configuration.DefaultSettingValue("")]
        public string BINANCE_API_KEY
        {
            get { return ((string)(this["BINANCE_API_KEY"])); }
            set { this["BINANCE_API_KEY"] = value; }
        }

        [System.Configuration.UserScopedSetting()]
        [System.Diagnostics.DebuggerNonUserCodeAttribute()]
        [System.Configuration.DefaultSettingValue("")]
        public string BINANCE_API_SECRET
        {
            get { return ((string)(this["BINANCE_API_SECRET"])); }
            set { this["BINANCE_API_SECRET"] = value; }
        }

        [System.Configuration.UserScopedSetting()]
        [System.Diagnostics.DebuggerNonUserCodeAttribute()]
        [System.Configuration.DefaultSettingValue("")]
        public string KUCOIN_API_KEY
        {
            get { return ((string)(this["KUCOIN_API_KEY"])); }
            set { this["KUCOIN_API_KEY"] = value; }
        }

        [System.Configuration.UserScopedSetting()]
        [System.Diagnostics.DebuggerNonUserCodeAttribute()]
        [System.Configuration.DefaultSettingValue("")]
        public string KUCOIN_API_SECRET
        {
            get { return ((string)(this["KUCOIN_API_SECRET"])); }
            set { this["KUCOIN_API_SECRET"] = value; }
        }
    }
}
