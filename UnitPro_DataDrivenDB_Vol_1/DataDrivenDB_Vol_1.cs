//using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;
using NUnit.Framework.Internal.Execution;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace UnitPro_DataDrivenDB_Vol_1
{
    [TestFixture]
    public class DataDrivenDB_Vol_1
    {
        IWebDriver _driver;
        [SetUp]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        public static IEnumerable<TestCaseData> GetData()
        { 
            var dbdata = DBDataSource.GetDBData();
            foreach (var item in dbdata)
            {
                yield return new TestCaseData(item.Username,item.Password);
            }
        }
        [Test, TestCaseSource(nameof(GetData))]
        public void TC_LoginDetailsPass(string _username, string _password)
        {
            _driver.FindElement(By.Id("username")).SendKeys(_username);
            _driver.FindElement(By.Id("password")).SendKeys(_password);
            _driver.FindElement(By.Id("login")).Click();
             NUnit.Framework.Assert.That(_driver.FindElement(By.ClassName("welcome_menu")).Text, Is.EqualTo("Welcome to Adactin Group of Hotels"));
        }
        [Test, TestCaseSource(nameof(GetData))]
        public void TC_LoginDetailsFail(string _username, string _password)
        {
            _driver.FindElement(By.Id("username")).SendKeys(_username);
            _driver.FindElement(By.Id("password")).SendKeys(_password);
            _driver.FindElement(By.Id("login")).Click();
            NUnit.Framework.Assert.That(_driver.FindElement(By.ClassName("auth_error")).Text, Is.EqualTo("Invalid Login details or Your Password might have expired. Click here to reset your password"));
        }
        [TearDown]
        public void DriverClose()
        {
            if(_driver !=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
    }
}
