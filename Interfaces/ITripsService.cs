namespace PaginationSolution.Interfaces;

using PaginationSolution.Models;

public interface ITripsService
{
    Task<bool> deleteTrip(string medallion);
    Task<bool> editTrip(TaxiTrip updatedTrip);
}