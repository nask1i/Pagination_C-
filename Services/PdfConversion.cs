using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PaginationSolution.Models;

public class PdfConversion : IDocument
{
    private readonly List<TaxiTrip> _trips;

    public PdfConversion(List<TaxiTrip> trips)
    {
        _trips = trips;
    }

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4.Landscape());
            page.Margin(1, Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(8));

            page.Header()
                .Text("Taxi Trips Report")
                .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

            page.Content()
                .PaddingVertical(1, Unit.Centimetre)
                .Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Text("Medallion").Bold(); 
                        header.Cell().Text("HackLicense").Bold();
                        header.Cell().Text("PickupDateTime").Bold();
                        header.Cell().Text("DropoffDateTime").Bold();
                        header.Cell().Text("TripTimeInSecs").Bold();
                        header.Cell().Text("TripDistance").Bold();
                        header.Cell().Text("PickupLongitude").Bold();
                        header.Cell().Text("PickupLatitude").Bold();
                        header.Cell().Text("DropoffLongitude").Bold();
                        header.Cell().Text("DropoffLatitude").Bold();
                        header.Cell().Text("PaymentType").Bold();
                        header.Cell().Text("FareAmount").Bold();
                        header.Cell().Text("Surcharge").Bold();
                        header.Cell().Text("MtaTax").Bold();
                        header.Cell().Text("TipAmount").Bold();
                        header.Cell().Text("TollsAmount").Bold();
                        header.Cell().Text("TotalAmount").Bold();
                                                //Medallion
                                                // HackLicense
                                                // PickupDateTime
                                                // DropoffDateTime
                                                // TripTimeInSecs
                                                // TripDistance
                                                // PickupLongitude
                                                // PickupLatitude
                                                // DropoffLongitude
                                                // DropoffLatitude
                                                // PaymentType
                                                // FareAmount
                                                // Surcharge
                                                // MtaTax
                                                // TipAmount
                                                // TollsAmount
                                                // TotalAmount
                    });

                    foreach (var trip in _trips)
                    {
                        table.Cell().Text(trip.Medallion ?? "");
                        table.Cell().Text(trip.HackLicense ?? "");
                        table.Cell().Text(trip.PickupDateTime?.ToString("g") ?? "");
                        table.Cell().Text(trip.DropoffDateTime?.ToString("g") ?? "");
                        table.Cell().Text(trip.TripTimeInSecs?.ToString() ?? "");
                        table.Cell().Text(trip.TripDistance?.ToString("N2") ?? "");
                        table.Cell().Text(trip.PickupLongitude?.ToString() ?? "");
                        table.Cell().Text(trip.PickupLatitude?.ToString() ?? "");
                        table.Cell().Text(trip.DropoffLongitude?.ToString() ?? "");
                        table.Cell().Text(trip.DropoffLatitude?.ToString() ?? "");
                        table.Cell().Text(trip.PaymentType ?? "");
                        table.Cell().Text(trip.FareAmount?.ToString("C") ?? "");
                        table.Cell().Text(trip.Surcharge?.ToString("C") ?? "");
                        table.Cell().Text(trip.MtaTax?.ToString("C") ?? "");
                        table.Cell().Text(trip.TipAmount?.ToString("C") ?? "");
                        table.Cell().Text(trip.TollsAmount?.ToString("C") ?? "");
                        table.Cell().Text(trip.TotalAmount?.ToString("C") ?? "");
                        //Medallion
                                                // HackLicense
                                                // PickupDateTime
                                                // DropoffDateTime
                                                // TripTimeInSecs
                                                // TripDistance
                                                // PickupLongitude
                                                // PickupLatitude
                                                // DropoffLongitude
                                                // DropoffLatitude
                                                // PaymentType
                                                // FareAmount
                                                // Surcharge
                                                // MtaTax
                                                // TipAmount
                                                // TollsAmount
                                                // TotalAmount
                    }
                });

            page.Footer()
                .AlignCenter()
                .Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
        });
    }
}
