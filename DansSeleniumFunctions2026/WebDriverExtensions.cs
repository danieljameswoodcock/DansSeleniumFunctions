using System.Collections.Generic;
using OpenQA.Selenium;

namespace Dans.SeleniumUtilities
{
    public static class WebDriverExtensions
    {
        /// <summary>
        /// Safely attempts to find an element without throwing an exception.
        /// </summary>
        public static bool TryFindElement(
            this IWebDriver driver,
            By by,
            out IWebElement? element)
        {
            try
            {
                element = driver.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                element = null;
                return false;
            }
        }

        /// <summary>
        /// Finds a single element by attribute/value pair.
        /// Example:
        /// driver.GetElementByAttribute("data-testid", "submit-button");
        /// </summary>
        public static IWebElement GetElementByAttribute(
            this IWebDriver driver,
            string attributeName,
            string attributeValue)
        {
            return driver.FindElement(
                By.XPath(GetXpathForAttribute(attributeName, attributeValue)));
        }

        /// <summary>
        /// Finds multiple elements by attribute/value pair.
        /// </summary>
        public static IEnumerable<IWebElement> GetElementsByAttribute(
            this IWebDriver driver,
            string attributeName,
            string attributeValue)
        {
            return driver.FindElements(
                By.XPath(GetXpathForAttribute(attributeName, attributeValue)));
        }

        /// <summary>
        /// Generates an XPath query for an attribute/value pair.
        /// </summary>
        public static string GetXpathForAttribute(
            string attributeName,
            string attributeValue)
        {
            return $"//*[@{attributeName}='{attributeValue}']";
        }
    }
}