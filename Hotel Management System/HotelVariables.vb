Module HotelVariables

    ' System Variables
    Public HotelName As String = "Hotel Management System"

    ' Guest Variables
    Public GuestID As Integer
    Public GuestName As String
    Public GuestPhone As String
    Public GuestEmail As String
    Public GuestAddress As String

    ' Room Variables
    Public RoomID As Integer
    Public RoomNumber As String
    Public RoomType As String
    Public RoomPrice As Decimal
    Public RoomStatus As String

    ' Booking Variables
    Public BookingID As Integer
    Public BookingDate As Date
    Public CheckInDate As Date
    Public CheckOutDate As Date
    Public NumberOfGuests As Integer
    Public BookingStatus As String

    ' Check-In and Check-Out Variables
    Public CheckInStatus As String
    Public CheckOutStatus As String

    ' Housekeeping Variables
    Public HousekeepingStatus As String
    Public CleaningStaff As String

    ' Billing Variables
    Public BillID As Integer
    Public TotalAmount As Decimal
    Public AmountPaid As Decimal
    Public Balance As Decimal
    Public PaymentMethod As String
    Public PaymentStatus As String

End Module