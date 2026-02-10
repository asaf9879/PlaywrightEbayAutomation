using Newtonsoft.Json;

namespace PlaywrightEbayAutomation.Utils
{
    public static class ConfigReader
    {
        public static TestData Load()
        {
            var json = File.ReadAllText("Data/testdata.json");
            return JsonConvert.DeserializeObject<TestData>(json);
        }
    }
}
