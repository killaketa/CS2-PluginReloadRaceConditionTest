namespace SharedTypesTest
{
    internal class CTestApi: ITestApi
    {
        public long testTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public long GetTestTime()
        {
            return testTime;
        }
    }
}
