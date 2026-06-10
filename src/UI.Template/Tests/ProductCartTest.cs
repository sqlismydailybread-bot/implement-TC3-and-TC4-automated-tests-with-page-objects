// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using NUnit.Framework;
using UI.Template.Pages;
using OpenQA.Selenium;

namespace UI.Template.Tests;

[TestFixture]
public class ProductCartTest : BaseTest
{
    [Test]
    [Description("TC4 – Průchod košíkem a nákup produktu")]
    public void TC4CartFlowAndProductPurchase()
    {
        // Arrange
        var homePage = new HomePage();
        homePage.Open();
        homePage.WaitForReady();

        // Act - Open product detail
        var productDetail = homePage.OpenProductByNameFromCategory("Cameras", "DSLR Camera X200");
        productDetail.WaitForReady();

        var expectedProduct = productDetail.ProductInfoForm.ToProductModel();

        // Act - Add to cart using internal method
        productDetail.ProductInfoForm.AddToCart();

        // Verify basket content
        homePage.Header.OpenBasketContainer();
        homePage.Header.GetNthProduct(1, out string cartProductName, out string cartProductDetail);

        Assert.Multiple(() =>
        {
            Assert.That(cartProductName, Is.EqualTo("DSLR Camera X200"), "Název produktu v košíku nesedí.");
            Assert.That(cartProductDetail, Contains.Substring(expectedProduct.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Cena v košíku nesedí.");
            Assert.That(homePage.Header.GetBasketCount(), Is.EqualTo(1), "Počet kusů v košíku neodpovídá.");
        });

        // Act - Checkout process
        var checkoutPage = homePage.Header.ClickCheckout();
        checkoutPage.WaitForReady();

        checkoutPage.FillCustomerDetails(
            firstName: "Radek",
            lastName: "Spáčil",
            street: "Hlavní 123",
            city: "Ostrava",
            zip: "70200",
            email: "radek.spacil@email.cz",
            phone: "777123456"
        );
        
        checkoutPage.SelectPaymentMethod("PayPal");
        
        // Defenzivní ošetření vyskakovacího okna (Alertu)
        try
        {
            var confirmationPage = checkoutPage.ClickPay();
            confirmationPage.WaitForReady();

            // Assert - Spustí se pouze pokud alert NEVYSKOČIL
            Assert.Multiple(() =>
            {
                Assert.That(confirmationPage.GetTotalPrice(), Is.EqualTo(expectedProduct.Price), "Výsledná cena na potvrzení objednávky nesedí.");
                Assert.That(confirmationPage.GetPaymentMethod(), Is.EqualTo("PayPal"), "Platební metoda na potvrzení objednávky nesedí.");
            });
        }
        catch (UnhandledAlertException ex)
        {
            // Vytáhneme text alertu přímo z výjimky, abychom se vyhnuli NoAlertPresentException
            string alertText = ex.AlertText ?? "Neznámý text chybové hlášky";

            // Shodíme test s čistým a jasným popisem reálného problému v aplikaci
            Assert.Fail($"Test selhal kvůli chybě e-shopu. Zobrazen Alert: '{alertText}'");
        }
    }
}