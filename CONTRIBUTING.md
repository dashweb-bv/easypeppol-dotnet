# Contributing

Did you find a problem, or do you miss something? [Open an issue](https://github.com/dashweb-bv/easypeppol-dotnet/issues). Never put an API key, an invoice or details of a customer in it.

The files in `src/Generated` are generated outside this repository, the types and methods from the [OpenAPI description](https://api.budgetinvoice.com/docs/peppol) of the API. A change there would be lost, so describe it in an issue. You can send a pull request for the other files. We take it over by hand, and it comes back here with the next version.

This package does the same as [easypeppol for Node.js](https://github.com/dashweb-bv/easypeppol) and always has the same version. So a change in what it does comes to every language at once.

You need the .NET SDK 10 or later:

```sh
dotnet test tests
```

This runs the tests against a server on your own computer. They send nothing to the API.
