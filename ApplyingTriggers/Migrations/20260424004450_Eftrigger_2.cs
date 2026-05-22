using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplyingTriggers.Migrations
{
    /// <inheritdoc />
    public partial class Eftrigger_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // create a trigger to check pay amount <= fee pending
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_CheckPaymentAmount
                ON FeeTransactions
                INSTEAD OF INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    IF EXISTS (
                        SELECT 1
                        FROM inserted i
                        JOIN Students s ON i.StudentId = s.StudentId
                        WHERE i.PaymentAmount > s.FeePending
                    )
                    BEGIN
                        RAISERROR('Payment amount cannot exceed fee pending.', 16, 1);
                        ROLLBACK TRANSACTION;
                    END
                    ELSE
                    BEGIN
                        INSERT INTO FeeTransactions (StudentId, TransactionDate, PaymentMode, PaymentAmount)
                        SELECT StudentId, TransactionDate, PaymentMode, PaymentAmount FROM inserted;
                    END
                END
                ");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
