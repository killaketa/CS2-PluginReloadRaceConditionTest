namespace SharedTypesTest
{
    internal class CTestApi: ITestApi
    {
        public long testTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public char testChar = 'a';
        public int testHash;

        public void SetHashCode()
        {
            testHash = this.GetHashCode();
        }
        public void SetTestChar(char newChar)
        {
            testChar = newChar;
        }

        public int GetTestHash()
        {
            return testHash;
        }
        public char GetTestChar()
        {
            return testChar;
        }
        public long GetTestTime()
        {
            return testTime;
        }
    }
}
