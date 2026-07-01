using ModelContextProtocol.Server;

using HotelMini.Repositories;
using HotelMini.DTOs;

namespace HotelMini.MCP;

[McpServerToolType]
public class PaymentTools
{
    private readonly PaymentRepository _repo =
        new PaymentRepository();

    // =========================================
    // CREATE PAYMENT
    // =========================================

    [McpServerTool(
        Name = "create_payment"
    )]
    public string CreatePayment(
        int bookingId,
        decimal amount,
        string provider,
        string paymentMethod,
        string transactionCode,
        string paymentStatus
    )
    {
        var validStatuses =
            new[]
            {
                "Pending",
                "Paid",
                "Failed",
                "Refunded"
            };

        if (
            !validStatuses.Contains(
                paymentStatus
            )
        )
        {
            return "Invalid payment status";
        }

        var dto =
            new CreatePaymentDto
            {
                BookingId =
                    bookingId,

                Amount =
                    amount,

                Provider =
                    provider,

                PaymentMethod =
                    paymentMethod,

                TransactionCode =
                    transactionCode,

                PaymentStatus =
                    paymentStatus
            };

        _repo.Create(dto);

        return
            $"Payment created successfully. Status: {paymentStatus}";
    }

    // =========================================
    // GET PAYMENT DETAIL
    // =========================================

    [McpServerTool(
        Name = "get_payment_detail"
    )]
    public object? GetPaymentDetail(
        int paymentId
    )
    {
        return _repo.GetById(
            paymentId
        );
    }

    // =========================================
    // GET ALL PAYMENTS
    // =========================================

    [McpServerTool(
        Name = "get_all_payments"
    )]
    public object GetAllPayments()
    {
        return _repo.GetAll();
    }

    // =========================================
    // UPDATE PAYMENT STATUS
    // =========================================

    [McpServerTool(
        Name = "update_payment_status"
    )]
    public string UpdatePaymentStatus(
        int paymentId,
        string status
    )
    {
        var validStatuses =
            new[]
            {
                "Pending",
                "Paid",
                "Failed",
                "Refunded"
            };

        if (
            !validStatuses.Contains(
                status
            )
        )
        {
            return "Invalid payment status";
        }

        _repo.UpdateStatus(
            paymentId,
            status
        );

        return
            $"Payment #{paymentId} updated to {status}";
    }

    // =========================================
    // DELETE PAYMENT
    // =========================================

    [McpServerTool(
        Name = "delete_payment"
    )]
    public string DeletePayment(
        int paymentId
    )
    {
        _repo.Delete(paymentId);

        return
            $"Payment #{paymentId} deleted";
    }

    // =========================================
    // GET UNPAID BOOKINGS
    // =========================================

    [McpServerTool(
        Name = "get_unpaid_bookings"
    )]
    public object GetUnpaidBookings()
    {
        return
            _repo.GetUnpaidBookings();
    }

    // =========================================
    // GET TOTAL REVENUE
    // =========================================

    [McpServerTool(
        Name = "get_total_revenue"
    )]
    public object GetTotalRevenue()
    {
        return new
        {
            totalRevenue =
                _repo.GetTotalRevenue()
        };
    }

    // =========================================
    // CUSTOMER - MY PAYMENTS
    // =========================================

    [McpServerTool(
        Name = "get_my_payments"
    )]
    public object GetMyPayments(
        int customerId
    )
    {
        return _repo.GetMyPayments(
            customerId
        );
    }
}