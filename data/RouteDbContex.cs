using Microsoft.EntityFrameworkCore;
using routeUygulama.Models;

namespace routeUygulama.data;

public class RouteDbContex : DbContext
{
    // Bu kısım mutlaka olmalı
    public RouteDbContex(DbContextOptions<RouteDbContex> options) : base(options)
    {
    }

    public DbSet<Haber> Haberler { get; set; }
}