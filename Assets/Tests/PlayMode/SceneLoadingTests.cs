
using NUnit.Framework;
using UnityEngine.SceneManagement;

[TestFixture]
public class SceneLoadingTests
{
    internal class SceneLoading
    {
        
        [Test]
        public void LoadScenes()
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}