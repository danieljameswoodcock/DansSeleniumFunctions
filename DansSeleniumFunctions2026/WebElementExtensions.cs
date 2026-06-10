using OpenQA.Selenium;

namespace Dans.SeleniumUtilities
{
    public static class WebElementExtensions
    {
        /// <summary>
        /// Gets the parent element of the current element.
        /// </summary>
        public static IWebElement GetParent(this IWebElement element)
        {
            return element.FindElement(By.XPath("./.."));
        }
    }
}