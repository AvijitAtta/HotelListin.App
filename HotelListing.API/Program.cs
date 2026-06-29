using HotelListing.API.Data;
using HotelListing.API.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Add services to the contianer
var connectionString = builder.Configuration.GetConnectionString("HotelListingDbConnectionString");
builder.Services.AddDbContext<HotelListingDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register grouped API services
builder.Services.AddApiServices();

var app = builder.Build();

// Configure middleware pipeline in a single, readable call
app.ConfigureApiPipeline();

app.Run();
