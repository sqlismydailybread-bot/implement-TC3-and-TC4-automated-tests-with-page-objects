// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using NUnit.Framework;
using UI.Template.Pages;
using UI.Template.Models;

namespace UI.Template.Tests;

[TestFixture]
public class ProductAdminTest : BaseTest
{
    [Test]
    [Description("TC3 – Přidání a ověření nového produktu")]
    public void TC3AddAndVerifyNewProduct()
    {
        // Arrange & Navigation
        var homePage = new HomePage();
        homePage.Open();
        homePage.WaitForReady();
        
        var adminPage = homePage.Header.OpenAdminPage();

        // Act - Create new product
        var editModal = adminPage.OpenAddNewProductContainer();
        editModal.SetName("Camera M25");
        editModal.SelectCategory("Cameras");
        editModal.SetPrice(50.5);
        editModal.SetStock(5);
        editModal.SelectImage("Camera 2");
        editModal.SetDescription("Camera");
        editModal.SaveChanges();

        // Act - Verify on E-shop
        homePage = adminPage.GoToEshopHome();
        homePage.WaitForReady();

        var productDetail = homePage.OpenProductByNameFromCategory("Cameras", "Camera M25");
        productDetail.WaitForReady();

        var createdProduct = productDetail.ProductInfoForm.ToProductModel();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(createdProduct.Name, Is.EqualTo("Camera M25"), "Název produktu na detailu nesedí.");
            Assert.That(createdProduct.Price, Is.EqualTo(50.5), "Cena produktu na detailu nesedí.");
            Assert.That(createdProduct.Stock, Is.EqualTo(5), "Skladová dostupnost na detailu nesedí.");
        });
    }
}