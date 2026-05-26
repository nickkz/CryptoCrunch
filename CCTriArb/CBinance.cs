using System;
using ExchangeSharp;

namespace CCTriArb
{
    class CBinance : CESExchange
    {
        public CBinance() : base()
        {
            API_KEY = Properties.Settings.Default.BINANCE_API_KEY;
            API_SECRET = Properties.Settings.Default.BINANCE_API_SECRET;
            api = new ExchangeBinanceAPI();
            api.LoadAPIKeysUnsecure(API_KEY, API_SECRET);
            Name = api.Name;
            getAccounts();
        }

        public override String exchangeUSD(String coinType)
        {
            return (coinType.Equals("USDT")) ? coinType : coinType + "USDT";
        }
    }
}
