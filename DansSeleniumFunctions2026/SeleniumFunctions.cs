/*#region Assembly Buzz.SeleniumUtilities, Version=1.0.27.0, Culture=neutral, PublicKeyToken=null
// C:\Users\woodcod\.nuget\packages\buzz.seleniumutilities\1.0.27\lib\net6.0\Buzz.SeleniumUtilities.dll
// Decompiled with ICSharpCode.Decompiler 7.1.0.6543
#endregion

using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Dans.SeleniumFunctions
{
    public static class DriverExtensions
    {
        private static string checkCssSelector(string cssSelector)
        {
            if (!cssSelector.StartsWith("."))
            {
                cssSelector = "." + cssSelector;
            }

            if (cssSelector.Contains(" "))
            {
                cssSelector = cssSelector.Replace(" > ", "|>|");
                cssSelector.Replace(" .", "~.");
                cssSelector = cssSelector.Replace(" ", ".");
                cssSelector.Replace("~.", " .");
                cssSelector = cssSelector.Replace("|>|", " > ");
            }

            return cssSelector;
        }

        private static bool WaitUntilElementVisible(this IWebDriver driver, By searchElementBy, int timeoutInSeconds)
        {
            By searchElementBy2 = searchElementBy;
            return new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds)).Until((IWebDriver drv) => drv.IsElementVisible(searchElementBy2));
        }

        private static bool WaitUntilElementNotVisible(this IWebDriver driver, By searchElementBy, int timeoutInSeconds)
        {
            By searchElementBy2 = searchElementBy;
            return new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds)).Until((IWebDriver drv) => !drv.IsElementVisible(searchElementBy2));
        }

        private static bool IsElementVisible(this IWebDriver driver, By searchElementBy)
        {
            try
            {
                return driver.FindElement(searchElementBy).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public static IWebElement GetElementByName(this IWebDriver driver, string name)
        {
            return driver.FindElement(By.Name(name));
        }

        public static IWebElement GetElementByLinkText(this IWebDriver driver, string linkText)
        {
            return driver.FindElement(By.LinkText(linkText));
        }

        public static IWebElement GetElementByCssSelector(this IWebDriver driver, string cssSelector)
        {
            cssSelector = checkCssSelector(cssSelector);
            return driver.FindElement(By.CssSelector(cssSelector));
        }

        public static IWebElement GetElementById(this IWebDriver driver, string id)
        {
            return driver.FindElement(By.Id(id));
        }

        public static IWebElement GetElementByXPath(this IWebDriver driver, string xPath)
        {
            return driver.FindElement(By.XPath(xPath));
        }

        public static bool WaitForElementPresentByName(this IWebDriver driver, string name, int seconds = 5)
        {
            return driver.WaitUntilElementVisible(By.Name(name), seconds);
        }

        public static bool WaitForElementPresentByLinkText(this IWebDriver driver, string linkText, int seconds = 5)
        {
            return driver.WaitUntilElementVisible(By.LinkText(linkText), seconds);
        }

        public static bool WaitForElementPresentByCssSelector(this IWebDriver driver, string cssSelector, int seconds = 5)
        {
            cssSelector = checkCssSelector(cssSelector);
            return driver.WaitUntilElementVisible(By.CssSelector(cssSelector), seconds);
        }

        public static bool WaitForElementPresentById(this IWebDriver driver, string id, int seconds = 5)
        {
            return driver.WaitUntilElementVisible(By.Id(id), seconds);
        }

        public static bool WaitForElementPresentByXPath(this IWebDriver driver, string xPath, int seconds = 5)
        {
            return driver.WaitUntilElementVisible(By.XPath(xPath), seconds);
        }

        public static bool WaitForElementNotPresentByName(this IWebDriver driver, string name, int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(By.Name(name), seconds);
        }

        public static bool WaitForElementNotPresentByLinkText(this IWebDriver driver, string linkText, int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(By.LinkText(linkText), seconds);
        }

        public static bool WaitForElementNotPresentByCssSelector(this IWebDriver driver, string cssSelector, int seconds = 5)
        {
            cssSelector = checkCssSelector(cssSelector);
            return driver.WaitUntilElementNotVisible(By.CssSelector(cssSelector), seconds);
        }

        public static bool WaitForElementNotPresentById(this IWebDriver driver, string id, int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(By.Id(id), seconds);
        }

        public static bool WaitForElementNotPresentByXPath(this IWebDriver driver, string xPath, int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(By.XPath(xPath), seconds);
        }

        public static void PerformActionOnElement(this IWebDriver driver, IWebElement element)
        {
            new Actions(driver).MoveToElement(element).Perform();
        }

        public static void ClickElement(this IWebDriver driver, IWebElement element)
        {
            new Actions(driver).MoveToElement(element).Click().Perform();
        }
    }
}
#if false // Decompilation log
'178' items in cache
------------------
Resolve: 'System.Runtime, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Found single assembly: 'System.Runtime, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Load from: 'C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\6.0.11\ref\net6.0\System.Runtime.dll'
------------------
Resolve: 'Microsoft.VisualStudio.TestPlatform.ObjectModel, Version=15.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Found single assembly: 'Microsoft.VisualStudio.TestPlatform.ObjectModel, Version=15.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Load from: 'C:\Users\woodcod\.nuget\packages\microsoft.testplatform.testhost\17.10.0\lib\netcoreapp3.1\Microsoft.VisualStudio.TestPlatform.ObjectModel.dll'
------------------
Resolve: 'WebDriver, Version=4.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'WebDriver, Version=4.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Users\woodcod\.nuget\packages\selenium.webdriver\4.22.0\lib\netstandard2.0\WebDriver.dll'
------------------
Resolve: 'System.Drawing.Primitives, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Found single assembly: 'System.Drawing.Primitives, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Load from: 'C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\6.0.11\ref\net6.0\System.Drawing.Primitives.dll'
------------------
Resolve: 'Microsoft.TestPlatform.CoreUtilities, Version=15.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Found single assembly: 'Microsoft.TestPlatform.CoreUtilities, Version=15.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
Load from: 'C:\Users\woodcod\.nuget\packages\microsoft.testplatform.testhost\17.10.0\lib\netcoreapp3.1\Microsoft.TestPlatform.CoreUtilities.dll'
#endif
*/


using Dans.SeleniumFunctions;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace Dans.SeleniumFunctions
{
    public static class DriverExtensions
    {
        private static string checkCssSelector(string cssSelector)
        {
            if (!cssSelector.StartsWith("."))
            {
                cssSelector = "." + cssSelector;
            }

            if (cssSelector.Contains(" "))
            {
                cssSelector = cssSelector.Replace(" > ", "|>|");
                cssSelector = cssSelector.Replace(" .", "~.");
                cssSelector = cssSelector.Replace(" ", ".");
                cssSelector = cssSelector.Replace("~.", " .");
                cssSelector = cssSelector.Replace("|>|", " > ");
            }

            return cssSelector;
        }

        private static bool WaitUntilElementVisible(
            this IWebDriver driver,
            By searchElementBy,
            int timeoutInSeconds)
        {
            By searchElementBy2 = searchElementBy;

            return new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeoutInSeconds))
                .Until(drv => drv.IsElementVisible(searchElementBy2));
        }

        private static bool WaitUntilElementNotVisible(
            this IWebDriver driver,
            By searchElementBy,
            int timeoutInSeconds)
        {
            By searchElementBy2 = searchElementBy;

            return new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeoutInSeconds))
                .Until(drv => !drv.IsElementVisible(searchElementBy2));
        }

        private static bool IsElementVisible(
            this IWebDriver driver,
            By searchElementBy)
        {
            try
            {
                return driver.FindElement(searchElementBy).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public static IWebElement GetElementByName(
            this IWebDriver driver,
            string name)
        {
            return driver.FindElement(By.Name(name));
        }

        public static IWebElement GetElementByLinkText(
            this IWebDriver driver,
            string linkText)
        {
            return driver.FindElement(By.LinkText(linkText));
        }

        public static IWebElement GetElementByCssSelector(
            this IWebDriver driver,
            string cssSelector)
        {
            cssSelector = checkCssSelector(cssSelector);

            return driver.FindElement(By.CssSelector(cssSelector));
        }

        public static IWebElement GetElementById(
            this IWebDriver driver,
            string id)
        {
            return driver.FindElement(By.Id(id));
        }

        public static IWebElement GetElementByXPath(
            this IWebDriver driver,
            string xPath)
        {
            return driver.FindElement(By.XPath(xPath));
        }

        public static bool WaitForElementPresentByName(
            this IWebDriver driver,
            string name,
            int seconds = 5)
        {
            try
            {
                return driver.WaitUntilElementVisible(
                    By.Name(name),
                    seconds);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new SelectorException(
                    "Name",
                    name,
                    ex);
            }
        }

        public static bool WaitForElementPresentByLinkText(
            this IWebDriver driver,
            string linkText,
            int seconds = 5)
        {
            try
            {
                return driver.WaitUntilElementVisible(
                    By.LinkText(linkText),
                    seconds);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new SelectorException(
                    "LinkText",
                    linkText,
                    ex);
            }
        }

        public static bool WaitForElementPresentByCssSelector(
            this IWebDriver driver,
            string cssSelector,
            int seconds = 5)
        {
            cssSelector = checkCssSelector(cssSelector);

            try
            {
                return driver.WaitUntilElementVisible(
                    By.CssSelector(cssSelector),
                    seconds);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new SelectorException(
                    "CssSelector",
                    cssSelector,
                    ex);
            }
        }

        public static bool WaitForElementPresentById(
            this IWebDriver driver,
            string id,
            int seconds = 5)
        {
            try
            {
                return driver.WaitUntilElementVisible(
                    By.Id(id),
                    seconds);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new SelectorException(
                    "Id",
                    id,
                    ex);
            }
        }

        public static bool WaitForElementPresentByXPath(
            this IWebDriver driver,
            string xPath,
            int seconds = 5)
        {
            try
            {
                return driver.WaitUntilElementVisible(
                    By.XPath(xPath),
                    seconds);
            }
            catch (WebDriverTimeoutException ex)
            {
                throw new SelectorException(
                    "XPath",
                    xPath,
                    ex);
            }
        }

        public static bool WaitForElementNotPresentByName(
            this IWebDriver driver,
            string name,
            int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(
                By.Name(name),
                seconds);
        }

        public static bool WaitForElementNotPresentByLinkText(
            this IWebDriver driver,
            string linkText,
            int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(
                By.LinkText(linkText),
                seconds);
        }

        public static bool WaitForElementNotPresentByCssSelector(
            this IWebDriver driver,
            string cssSelector,
            int seconds = 5)
        {
            cssSelector = checkCssSelector(cssSelector);

            return driver.WaitUntilElementNotVisible(
                By.CssSelector(cssSelector),
                seconds);
        }

        public static bool WaitForElementNotPresentById(
            this IWebDriver driver,
            string id,
            int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(
                By.Id(id),
                seconds);
        }

        public static bool WaitForElementNotPresentByXPath(
            this IWebDriver driver,
            string xPath,
            int seconds = 5)
        {
            return driver.WaitUntilElementNotVisible(
                By.XPath(xPath),
                seconds);
        }

        public static void PerformActionOnElement(
            this IWebDriver driver,
            IWebElement element)
        {
            new Actions(driver)
                .MoveToElement(element)
                .Perform();
        }

        public static void ClickElement(
            this IWebDriver driver,
            IWebElement element)
        {
            new Actions(driver)
                .MoveToElement(element)
                .Click()
                .Perform();
        }
    }
}