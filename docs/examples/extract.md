# Extract exact spans

Copy exact values out of a text, with the probability that each one is not stated.

This example assumes `using Inception;` is in scope and `apiKey` contains your Inception API key.

```csharp
using var client = new InceptionClient(apiKey);
// Every field returns the exact words and their character offsets, so nothing is paraphrased.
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
// `NotStated` separates "the text does not say" from "the model is unsure".
Console.WriteLine($"No email: {customer.NotStated["email"]:P0}");
```