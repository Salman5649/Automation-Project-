using System;
using System.Threading;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

internal class Program
{
    private static void Main(string[] args)
    {
        string url = "https://172.20.17.44:446/Account/Login?ReturnUrl=%2F";
        string username = "aftab.hossain";
        string password = "123456";

        // Desktop download folder
        string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "NIXDownloads");
        if (!Directory.Exists(downloadPath))
            Directory.CreateDirectory(downloadPath);

        var options = new ChromeOptions();
        options.AddArgument("--incognito");
        options.AddArgument("--ignore-certificate-errors");
        options.AcceptInsecureCertificates = true;
        options.AddUserProfilePreference("download.default_directory", downloadPath);
        options.AddUserProfilePreference("download.prompt_for_download", false);
        options.AddUserProfilePreference("download.directory_upgrade", true);
        options.AddUserProfilePreference("safebrowsing.enabled", true);

        IWebDriver driver = new ChromeDriver(options);
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        driver.Manage().Window.Maximize();

        try
        {
            // --- LOGIN ---
            driver.Navigate().GoToUrl(url);
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("username"))).SendKeys(username);
            driver.FindElement(By.Id("FormData_Password")).SendKeys(password);
            driver.FindElement(By.XPath("//button[@type='submit']")).Click();

            // --- SALES REPORT NAVIGATION ---
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//p[text()='IIG PostPaid']"))).Click();
            Console.WriteLine("Clicked on IIG PostPaid.");

            wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("a[data-mycustom-tab='Sales Report']"))).Click();
            Console.WriteLine("Clicked on Sales Report tab.");

            Thread.Sleep(2000);

            // --- SELECT CLIENT ---
            var selectElement = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("select.salesClient.select2")));
            new SelectElement(selectElement).SelectByText("Aftab IT Limited");
            Console.WriteLine("Selected client 'Aftab IT Limited'.");

            // --- DATE PICKER ---
            var dateInput = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("txtSalesDate")));
            dateInput.Click();
            NavigateToMonthYear(driver, wait, "Jul 2025");
            Thread.Sleep(2000);
            TryClick(wait, By.XPath("//td[contains(@class,'available') and text()='1']"), "Clicked day 1");
            Thread.Sleep(2000);
            TryClick(wait, By.XPath("//td[contains(@class,'available') and text()='31']"), "Clicked day 31");
            Thread.Sleep(2000);

            // --- APPLY FILTER ---
            JsClick(driver, wait, By.CssSelector("button.applyBtn.btn.btn-sm.btn-primary"), "Clicked Apply button");
            JsClick(driver, wait, By.Id("btnFilterSales"), "Clicked Filter button");
            JsClick(driver, wait, By.CssSelector("button.btn.btn-info.btn-sm.dropdown-toggle"), "Clicked Action button");
            Thread.Sleep(2000);

            // --- WORKING TAB ---
            ActivateWorkingTab(driver, wait);
            Thread.Sleep(2000);

            // --- SELECT CLIENT IN WORKING TAB ---
            SelectWorkingTabClient(driver, wait, "Bangladesh Export Import Company Ltd.");
            Thread.Sleep(2000);

            // --- SELECT INVOICE IN WORKING TAB ---
            SelectWorkingTabInvoice(driver, wait, "_012203088_SComm_IIG");
            Thread.Sleep(2000);

            // --- FILTER ---
            ReClickButton(driver, wait, By.Id("btnFilter"), "Clicked Filter button in Working tab");
            Thread.Sleep(2000);


            // --- DRAFT ---
            ReClickButton(driver, wait, By.Id("btnDraft"), "Clicked Draft button");
            ReClickButton(driver, wait, By.CssSelector("button.swal2-confirm.swal2-styled"), "Clicked Yes in Draft popup");
            ReClickButton(driver, wait, By.XPath("//button[contains(@class,'swal2-confirm') and text()='OK']"), "Clicked OK in Draft success popup");
            Thread.Sleep(2000);
            // --- DUPLICATE & DELETE ---
            PerformDuplicateDelete(driver, wait);
            Thread.Sleep(2000);

            // --- INVOICE PREVIEW & CLOSE ---
            ReClickButton(driver, wait, By.Id("btnPrintInvoice"), "Clicked Invoice button");
            Thread.Sleep(2000);


            // --- CLOSE MODAL FASTER (3s wait) ---
            try
            {
                WebDriverWait fastWait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                By closeButtonLocator = By.CssSelector("#invoicePrintPreviewModal_IIG .modal-footer button.btn.btn-secondary.waves-effect");
                var closeBtn = fastWait.Until(ExpectedConditions.ElementToBeClickable(closeButtonLocator));
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", closeBtn);
                fastWait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.Id("invoicePrintPreviewModal_IIG")));
                Console.WriteLine("Clicked Close button fast, modal closed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fast Close failed, trying backup... " + ex.Message);
                try
                {
                    var backupBtn = driver.FindElement(By.XPath("//*[@id='invoicePrintPreviewModal_IIG']/div/div/div[3]/button[2]"));
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", backupBtn);
                    Console.WriteLine("Clicked Close button on backup.");
                }
                catch (Exception innerEx)
                {
                    Console.WriteLine("Backup Close failed: " + innerEx.Message);
                }
            }

            // --- SWITCH TO INVOICE TAB ---
            ActivateInvoiceTab(driver, wait);
            Thread.Sleep(2000);
            // --- SELECT CLIENT IN INVOICE TAB ---
            SelectInvoiceTabClient(driver, wait, "Bangladesh Export Import Company Ltd.");
            Thread.Sleep(2000);
            // --- SELECT MONTH IN INVOICE TAB ---
            SelectInvoiceMonth(driver, wait, "July");
            Thread.Sleep(2000);
            // --- CLICK FILTER BUTTON IN INVOICE TAB ---
            ClickInvoiceFilter(driver, wait);
            Thread.Sleep(2000);
            // --- CLICK DETAILS BUTTON IN INVOICE TAB ---
            ClickInvoiceDetails(driver, wait);
            Thread.Sleep(2000);
            // --- CLOSE DETAILS MODAL ---
            CloseInvoiceDetailsModal(driver, wait);
            Thread.Sleep(2000);
            // --- SWITCH TO COMPLETED TAB ---
            ActivateCompletedTab(driver, wait);
            Thread.Sleep(2000);
            // --- SELECT CLIENT IN COMPLETED TAB ---
            SelectCompletedTabClient(driver, wait, "Access Telecom (BD) Ltd.");
            Thread.Sleep(2000);
            // --- SELECT MONTH IN COMPLETED TAB ---
            SelectCompletedTabMonth(driver, wait, "July");
            Thread.Sleep(2000);
            // --- CLICK FILTER BUTTON IN COMPLETED TAB ---
            ClickCompletedTabFilter(driver, wait);
            Thread.Sleep(2000);
            // --- CLICK DETAILS BUTTON IN COMPLETED TAB ---
            ClickCompletedDetails(driver, wait);
            Thread.Sleep(2000);
            // --- CLOSE DETAILS MODAL ---
            CloseCompletedDetailsModal(driver, wait);
            Thread.Sleep(2000);
            // --- SWITCH TO BULK FINALIZE TAB ---
            ActivateBulkFinalizeTab(driver, wait);
            Thread.Sleep(2000);
            // --- SWITCH TO PENDING REPORT TAB (FAST) ---
            ActivatePendingReportTabFast(driver);
            // Wait 2 seconds
            Thread.Sleep(2000);
            // --- SWITCH TO BTRC REPORT TAB (FAST) ---
            ActivateBTRCReportTabFast(driver);
            Thread.Sleep(2000);
            SelectBTRCTabMonth(driver, wait, "July");
            Thread.Sleep(2000);
            ClickBTRCFilter(driver, wait);
            Thread.Sleep(500); // optional short wait for filter to render
            ScrollToBottom(driver);
            Thread.Sleep(2000);
            Logout(driver, wait);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error occurred: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Execution complete. Browser kept open for inspection.");
        }
    }

    // --- HELPER METHODS ---
    private static void NavigateToMonthYear(IWebDriver driver, WebDriverWait wait, string targetMonthYear)
    {
        while (true)
        {
            var current = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("th.month"))).Text.Trim();
            if (current == targetMonthYear) break;
            driver.FindElement(By.CssSelector("th.prev.available")).Click();
            Thread.Sleep(500);
        }
    }

    private static void TryClick(WebDriverWait wait, By by, string msg)
    {
        try { wait.Until(ExpectedConditions.ElementToBeClickable(by)).Click(); Console.WriteLine(msg); }
        catch (Exception ex) { Console.WriteLine($"Failed clicking {by}: {ex.Message}"); }
    }

    private static void JsClick(IWebDriver driver, WebDriverWait wait, By by, string msg)
    {
        try
        {
            var el = wait.Until(ExpectedConditions.ElementToBeClickable(by));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
            Console.WriteLine(msg);
        }
        catch (Exception ex) { Console.WriteLine($"JS click failed for {by}: {ex.Message}"); }
    }

    private static void ReClickButton(IWebDriver driver, WebDriverWait wait, By by, string msg)
    {
        var el = wait.Until(ExpectedConditions.ElementToBeClickable(by));
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
        Console.WriteLine(msg);
        Thread.Sleep(500);
    }

    private static void ActivateWorkingTab(IWebDriver driver, WebDriverWait wait)
    {
        var workingTab = wait.Until(ExpectedConditions.ElementExists(By.CssSelector("a.nav-link[href='#running']")));
        ((IJavaScriptExecutor)driver).ExecuteScript(@"
            var el = arguments[0];
            el.click();
            el.dispatchEvent(new Event('shown.bs.tab', { bubbles: true }));
        ", workingTab);
        wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#running.active.show")));
        Console.WriteLine("Activated Working tab.");
    }

    private static void SelectWorkingTabClient(IWebDriver driver, WebDriverWait wait, string clientName)
    {
        var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
            By.CssSelector("#running span.select2-selection--single:nth-of-type(1)")));
        dropdown.Click();
        var searchBox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input.select2-search__field")));
        searchBox.SendKeys(clientName);
        Thread.Sleep(1000);
        var option = wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath($"//li[contains(@class,'select2-results__option') and text()='{clientName}']")));
        option.Click();
        Console.WriteLine($"Selected client '{clientName}' in Working tab.");
    }

    private static void SelectWorkingTabInvoice(IWebDriver driver, WebDriverWait wait, string invoice)
    {
        var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath("//div[@id='running']//span[contains(@class,'select2-selection') and ./span[@title='Select Invoice']]")));
        dropdown.Click();
        var searchBox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input.select2-search__field")));
        searchBox.SendKeys(invoice);
        Thread.Sleep(1000);
        var option = wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath($"//li[contains(@class,'select2-results__option') and text()='{invoice}']")));
        option.Click();
        Console.WriteLine($"Selected invoice '{invoice}' in Working tab.");
    }

    private static void PerformDuplicateDelete(IWebDriver driver, WebDriverWait wait)
    {
        // Duplicate
        ReClickButton(driver, wait, By.CssSelector("#running button.btn.btn-primary.btn-sm.dropdown-toggle"), "Clicked Action button");
        ReClickButton(driver, wait, By.CssSelector("input.htCheckboxRendererInput[data-row='0'][data-col='0']"), "Selected first checkbox");
        ReClickButton(driver, wait, By.Id("btnDuplicate"), "Clicked Duplicate option");
        ReClickButton(driver, wait, By.XPath("//button[contains(@class,'swal2-confirm') and text()='Yes']"), "Clicked Yes in Duplicate popup");
        ReClickButton(driver, wait, By.XPath("//button[contains(@class,'swal2-confirm') and text()='OK']"), "Clicked OK in Duplicate popup");

        // Delete
        ReClickButton(driver, wait, By.CssSelector("#running button.btn.btn-primary.btn-sm.dropdown-toggle"), "Clicked Action button again");
        ReClickButton(driver, wait, By.CssSelector("input.htCheckboxRendererInput[data-row='0'][data-col='0']"), "Selected first checkbox again");
        ReClickButton(driver, wait, By.Id("btnDelete"), "Clicked Delete option");
        ReClickButton(driver, wait, By.XPath("//button[contains(@class,'swal2-confirm') and text()='Yes']"), "Clicked Yes in Delete popup");
        ReClickButton(driver, wait, By.XPath("//button[contains(@class,'swal2-confirm') and text()='OK']"), "Clicked OK in Delete popup");
    }

    private static void ActivateInvoiceTab(IWebDriver driver, WebDriverWait wait)
    {
        var invoiceTab = wait.Until(ExpectedConditions.ElementExists(
            By.CssSelector("a.nav-link[data-mycustom-tab='Invoice']")));
        ((IJavaScriptExecutor)driver).ExecuteScript(@"
            var el = arguments[0];
            el.click();
            el.dispatchEvent(new Event('shown.bs.tab', { bubbles: true }));
        ", invoiceTab);
        wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#invoice")));
        Console.WriteLine("Activated Invoice tab.");
    }

    private static void SelectInvoiceTabClient(IWebDriver driver, WebDriverWait wait, string clientName)
    {
        try
        {
            var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#invoice span.select2-selection--single")));
            dropdown.Click();
            var searchBox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input.select2-search__field")));
            searchBox.SendKeys(clientName);
            Thread.Sleep(1000);
            var option = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//li[contains(@class,'select2-results__option') and text()='{clientName}']")));
            option.Click();
            Console.WriteLine($"Selected client '{clientName}' in Invoice tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed selecting client in Invoice tab: {ex.Message}");
        }
    }
    private static void SelectInvoiceMonth(IWebDriver driver, WebDriverWait wait, string monthName)
    {
        try
        {
            // Click on the Select Month dropdown
            var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("span#select2-ddlMonthPrint-container")));
            dropdown.Click();

            // Type into search box
            var searchBox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input.select2-search__field")));
            searchBox.SendKeys(monthName);
            Thread.Sleep(1000); // allow options to load

            // Select the option
            var option = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//li[contains(@class,'select2-results__option') and text()='{monthName}']")));
            option.Click();

            Console.WriteLine($"Selected month '{monthName}' in Invoice tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed selecting month in Invoice tab: {ex.Message}");
        }
    }
    private static void ClickInvoiceFilter(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var filterButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#invoice > div.row > div:nth-child(4) > button")));
            filterButton.Click();
            Console.WriteLine("Clicked Filter button in Invoice tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to click Filter button in Invoice tab: {ex.Message}");
        }
    }
        private static void ClickInvoiceDetails(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var detailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#dataTablePrint > tbody > tr > td:nth-child(6) > a.btn.btn-primary.btn-sm.waves-effect.waves-light")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", detailsButton);
            Console.WriteLine("Clicked Details button in Invoice tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to click Details button in Invoice tab: {ex.Message}");
        }
    }
    private static void CloseInvoiceDetailsModal(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            WebDriverWait fastWait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            By closeBtnLocator = By.CssSelector("#viewModalPrint .modal-footer button.btn.btn-secondary.waves-effect");
            var closeBtn = fastWait.Until(ExpectedConditions.ElementToBeClickable(closeBtnLocator));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", closeBtn);
            fastWait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.Id("viewModalPrint")));
            Console.WriteLine("Clicked Close button in Invoice Details modal.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to click Close button in Invoice Details modal: " + ex.Message);
        }
    }
    private static void ActivateCompletedTab(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var completedTab = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("a[data-mycustom-tab='Completed']")));
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
            var el = arguments[0];
            el.click();
            el.dispatchEvent(new Event('shown.bs.tab', { bubbles: true }));
        ", completedTab);

            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#completed")));
            Console.WriteLine("Switched to Completed tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to switch to Completed tab: {ex.Message}");
        }
    }
    private static void SelectCompletedTabClient(IWebDriver driver, WebDriverWait wait, string clientName)
    {
        try
        {
            // Wait until Completed tab content is visible
            wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#completed")));

            // Step 1: Click on the Select Client dropdown
            var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#completed > div.row > div:nth-child(1) > span")));
            dropdown.Click();

            // Step 2: Wait for search input to appear
            var searchBox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input.select2-search__field")));
            searchBox.SendKeys(clientName);
            Thread.Sleep(1000); // allow results to load

            // Step 3: Click the desired client option
            var option = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//li[contains(@class,'select2-results__option') and text()='{clientName}']")));
            option.Click();

            Console.WriteLine($"Selected client '{clientName}' in Completed tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to select client in Completed tab: {ex.Message}");
        }
    }
    private static void SelectCompletedTabMonth(IWebDriver driver, WebDriverWait wait, string monthName)
    {
        try
        {
            // Step 1: Click on the Select Month dropdown
            var monthDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#select2-ddlMonthCompleted-container")));
            monthDropdown.Click();

            // Step 2: Wait for the month option to appear
            var monthOption = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//li[contains(@class,'select2-results__option') and text()='{monthName}']")));
            monthOption.Click();

            Console.WriteLine($"Selected month '{monthName}' in Completed tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to select month in Completed tab: {ex.Message}");
        }
    }
    private static void ClickCompletedTabFilter(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var filterButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#completed > div.row > div:nth-child(4) > button")));
            filterButton.Click();
            Console.WriteLine("Clicked Filter button in Completed tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to click Filter button in Completed tab: {ex.Message}");
        }
    }
    private static void ClickCompletedDetails(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var detailsButton = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.CssSelector("#dataTableCompleted > tbody > tr > td:nth-child(9) > button")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", detailsButton);
            Console.WriteLine("Clicked Details button in Completed tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to click Details button in Completed tab: {ex.Message}");
        }
    }
    private static void CloseCompletedDetailsModal(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            WebDriverWait fastWait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            By closeBtnLocator = By.CssSelector("#dataModalCompleted .modal-header button.btn-close");
            var closeBtn = fastWait.Until(ExpectedConditions.ElementToBeClickable(closeBtnLocator));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", closeBtn);
            fastWait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.Id("dataModalCompleted")));
            Console.WriteLine("Clicked Close button in Completed tab Details modal.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to click Close button in Completed tab Details modal: " + ex.Message);
        }
    }
    private static void ActivateBulkFinalizeTab(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var bulkFinalizeTab = driver.FindElement(By.CssSelector("#layout-wrapper li:nth-child(4) a span.d-none.d-sm-block"));
            ((IJavaScriptExecutor)driver).ExecuteScript(@"
            var el = arguments[0].parentElement; 
            el.click(); 
            el.dispatchEvent(new Event('shown.bs.tab', { bubbles: true }));
        ", bulkFinalizeTab);

            Thread.Sleep(2000); // short wait to allow tab content to load
            Console.WriteLine("Switched to Bulk Finalize tab quickly.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to switch to Bulk Finalize tab: {ex.Message}");
        }
    }

    private static void ActivatePendingReportTabFast(IWebDriver driver)
    {
        try
        {
            // Direct JS click on the parent <a> element
            string script = @"
            var tab = document.querySelector('#layout-wrapper li:nth-child(5) a');
            if(tab){ tab.click(); }
        ";
            ((IJavaScriptExecutor)driver).ExecuteScript(script);
            Console.WriteLine("Switched to Pending Report tab (fast).");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to switch to Pending Report tab: " + ex.Message);
        }
    }
    private static void ActivateBTRCReportTabFast(IWebDriver driver)
    {
        try
        {
            // Direct JS click on the parent <a> element
            string script = @"
            var tab = document.querySelector('#layout-wrapper li:nth-child(7) a');
            if(tab){ tab.click(); }
        ";
            ((IJavaScriptExecutor)driver).ExecuteScript(script);
            Console.WriteLine("Switched to BTRC Report tab (fast).");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to switch to BTRC Report tab: " + ex.Message);
        }
    }
    private static void SelectBTRCTabMonth(IWebDriver driver, WebDriverWait wait, string month)
    {
        try
        {
            // Click the Select Month dropdown
            var dropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("select2-ddlMonthBTRC-container")));
            dropdown.Click();
            Thread.Sleep(500); // short pause to let options render

            // Click the desired month option
            var option = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//li[contains(@id,'select2-ddlMonthBTRC-result') and text()='{month}']")));
            option.Click();
            Console.WriteLine($"Selected month '{month}' in BTRC tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to select month in BTRC tab: {ex.Message}");
        }
    }
    private static void ClickBTRCFilter(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            var filterBtn = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("btnFilterBTRC")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", filterBtn);
            Console.WriteLine("Clicked Filter button in BTRC tab.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to click BTRC Filter button: " + ex.Message);
        }
    }
    private static void ScrollToBottom(IWebDriver driver)
    {
        try
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
            Console.WriteLine("Scrolled to the bottom of the page.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to scroll: " + ex.Message);
        }
    }
    private static void Logout(IWebDriver driver, WebDriverWait wait)
    {
        try
        {
            // Click user dropdown
            var userDropdown = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("page-header-user-dropdown")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", userDropdown);
            Thread.Sleep(500); // short wait for dropdown to render

            // Click logout
            var logoutBtn = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("btnLogOut")));
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", logoutBtn);

            Console.WriteLine("Clicked Logout successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to logout: " + ex.Message);
        }
    }
}