namespace SharedTypesTest
{
    public interface ITestApi
    {
        public void SetHashCode();
        public void SetTestChar(char newChar);

        public int GetTestHash();
        public char GetTestChar();
        public long GetTestTime();
    }
}
