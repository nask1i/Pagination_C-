using PaginationSolution.Models;

namespace PaginationSolution.Data;
using Microsoft.EntityFrameworkCore;

public class TaxiDb : DbContext
{
    public TaxiDb(DbContextOptions<TaxiDb> options) : base(options) { }

    public DbSet<TaxiTrip> TaxiTrips => Set<TaxiTrip>(); 
}