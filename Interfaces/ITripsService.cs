namespace PaginationSolution.Interfaces;

using PaginationSolution.Models;

public interface ITripsService
{
    Task<bool> deleteTrip(int id);
    Task<bool> editTrip(TaxiTrip updatedTrip);
    Task<bool> createTrip(TaxiTrip newTrip);
}