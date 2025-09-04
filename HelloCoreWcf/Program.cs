using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

var builder = WebApplication.CreateBuilder(args);

// Register CoreWCF services
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

// Register service implementation
builder.Services.AddSingleton<HelloService>();

var app = builder.Build();

// Map SOAP endpoint (Binding + Address + Contract)
app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<HelloService>();
    serviceBuilder.AddServiceEndpoint<HelloService, IHelloService>(
        new BasicHttpBinding(),
        "/HelloService.svc");
});

// Enable metadata (WSDL) at /HelloService.svc?wsdl
var smb = app.Services.GetRequiredService<ServiceMetadataBehavior>();
smb.HttpGetEnabled = true;

app.Run();
