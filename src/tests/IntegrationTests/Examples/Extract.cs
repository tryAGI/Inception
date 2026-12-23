/*
order: 21
title: Extract exact spans
slug: extract

Copy exact values out of a text, with the probability that each one is not stated.
*/
namespace Inception.IntegrationTests;

public partial class Tests
{
    [TestMethod, TestCategory("Live")]
    public async Task Example_Extract()
    {
        using var client = GetAuthenticatedClient();
        //// Every field returns the exact words and their character offsets, so nothing is paraphrased.
        var response = await client.Decisions.CreateDecisionAsync(new DecisionRequest
        {
            Model = "mercury-decide", State = "Hi, this is Maria Lopez. Order #A-1042 arrived broken, call me on 415-555-0199.",
            Questions = new()
            {
                ["customer"] = new ExtractQuestion
                {
                    Criteria = new()
                    {
                        ["name"] = "The customer's full name",
                        ["phone"] = "The customer's phone number",
                        ["email"] = "The customer's email address",
                    },
                },
            },
        });
        var customer = response.Answers["customer"].Extract!;
        Console.WriteLine(customer.Spans["name"].FirstOrDefault()?.Text);
        //// `NotStated` separates "the text does not say" from "the model is unsure".
        Console.WriteLine($"No email: {customer.NotStated["email"]:P0}");
        customer.Spans["phone"].Should().Contain(span => span.Text.Contains("0199"));
        customer.NotStated["email"].Should().BeGreaterThan(0.5);
    }
}
