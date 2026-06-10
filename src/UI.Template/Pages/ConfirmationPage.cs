using OpenQA.Selenium;
using UI.Template.Components.Basic;

namespace UI.Template.Pages;

public class ConfirmationPage : BasePage
{
    private readonly Simple TotalPriceLabel = new(By.XPath("//*[@ko-id='summary-total-price']"));
    private readonly Simple PaymentMethodLabel = new(By.XPath("//*[@ko-id='summary-payment-method']"));

    public ConfirmationPage() : base("/confirmation")
    {
    }

    public double GetTotalPrice()
    {
        var text = TotalPriceLabel.GetText();
        // Vytáhne z textu pouze čísla a tečku (očistí od symbolů měny)
        var numberString = System.Text.RegularExpressions.Regex.Match(text, @"\d+(\.\d+)?").Value;
        return double.Parse(numberString, System.Globalization.CultureInfo.InvariantCulture);
    }

    public string GetPaymentMethod()
    {
        return PaymentMethodLabel.GetText();
    }
}