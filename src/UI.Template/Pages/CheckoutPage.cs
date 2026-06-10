// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using OpenQA.Selenium;
using UI.Template.Components.Basic;

namespace UI.Template.Pages;

public class CheckoutPage : BasePage
{
    private readonly TextInput FirstNameInput = new(By.Id("firstName"));
    private readonly TextInput LastNameInput = new(By.Id("lastName"));
    private readonly TextInput StreetInput = new(By.Id("street"));
    private readonly TextInput CityInput = new(By.Id("city"));
    private readonly TextInput ZipInput = new(By.Id("zipCode"));
    private readonly TextInput EmailInput = new(By.Id("email"));
    private readonly TextInput PhoneInput = new(By.Id("phoneNumber"));
    private readonly DropDownList PaymentMethodDropdown = new(By.Id("paymentMethod"));
    private readonly Button PayButton = new(By.XPath("//button[@ko-id='pay-button']"));

    public CheckoutPage() : base("/checkout")
    {
    }

    public void FillCustomerDetails(string firstName, string lastName, string street, string city, string zip, string email, string phone)
    {
        FirstNameInput.SendKeys(firstName);
        LastNameInput.SendKeys(lastName);
        StreetInput.SendKeys(street);
        CityInput.SendKeys(city);
        ZipInput.SendKeys(zip);
        EmailInput.SendKeys(email);
        PhoneInput.SendKeys(phone);
    }

    public void SelectPaymentMethod(string method)
    {
        PaymentMethodDropdown.SelectByText(method);
    }

    public ConfirmationPage ClickPay()
    {
        PayButton.Click();
        return new ConfirmationPage();
    }
}