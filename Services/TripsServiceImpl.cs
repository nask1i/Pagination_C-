using PaginationSolution.Interfaces;
using PaginationSolution.Data;
using Microsoft.EntityFrameworkCore;
using PaginationSolution.Models;

namespace PaginationSolution.Services;

//public class TripService(TaxiDb taxiDb) : ITripsService
// {
// private readonly TaxiDb _taxiDb = taxiDb;
public class TripService(IDbContextFactory<TaxiDb> dbFactory) : ITripsService
{
    private readonly IDbContextFactory<TaxiDb> _dbFactory = dbFactory;

    public async Task<bool> deleteTrip(int id)
    {//when working with blazor injecting a single scoped DbContext into a service can lead to threading
        //conflicts because DbContext is not thread safe. solution: use IDbContextFactory
        await using var context = await _dbFactory.CreateDbContextAsync();
        var trip = await context.TaxiTrips.FindAsync(id);
        if (trip == null)
        {
            return false;
        }

        context.TaxiTrips.Remove(trip);
        await context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> createTrip(TaxiTrip newTrip)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();

        DateTime local = DateTime.Now;
        newTrip.CreatedAt = local;
        newTrip.UpdatedAt = local;

        context.TaxiTrips.Add(newTrip);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> editTrip(TaxiTrip updatedTrip)
    {
        await using var context = await _dbFactory.CreateDbContextAsync();
        
        var trip = await context.TaxiTrips.FindAsync(updatedTrip.Id);
        if (trip == null)
        {
            return false;
        }
        
        ApplyEditableFields(trip, updatedTrip);
        trip.UpdatedAt = DateTime.Now;
        
        await context.SaveChangesAsync();
        
        return true;
    }

    public static void ApplyEditableFields(TaxiTrip trip, TaxiTrip updatedTrip)
    {
        trip.Medallion = updatedTrip.Medallion;
        trip.HackLicense = updatedTrip.HackLicense;
        trip.PickupDateTime = updatedTrip.PickupDateTime;
        trip.DropoffDateTime = updatedTrip.DropoffDateTime;
        trip.TripTimeInSecs = updatedTrip.TripTimeInSecs;
        trip.TripDistance = updatedTrip.TripDistance;
        trip.PickupLongitude = updatedTrip.PickupLongitude;
        trip.PickupLatitude = updatedTrip.PickupLatitude;
        trip.DropoffLongitude = updatedTrip.DropoffLongitude;
        trip.DropoffLatitude = updatedTrip.DropoffLatitude;
        trip.PaymentType = updatedTrip.PaymentType;
        trip.FareAmount = updatedTrip.FareAmount;
        trip.Surcharge = updatedTrip.Surcharge;
        trip.MtaTax = updatedTrip.MtaTax;
        trip.TipAmount = updatedTrip.TipAmount;
        trip.TollsAmount = updatedTrip.TollsAmount;
        trip.TotalAmount = updatedTrip.TotalAmount;
    }
}