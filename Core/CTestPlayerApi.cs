using CounterStrikeSharp.API.Core;

namespace SharedTypesTest
{
    internal class CTestPlayerApi : ITestPlayerApi
    {
        public long testTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public CCSPlayerController controller;

        public CTestPlayerApi(CCSPlayerController player) {
            controller = player;
        }

        public long GetTestTime()
        {
            return testTime;
        }
    }
}
