# Updated Booking and Payment Flow

## Summary of Changes

### 1. **New Booking → Payment Workflow**

The booking process has been updated to immediately redirect tenants to the payment page after confirming their booking.

#### Previous Flow:
```
Book Apartment → Confirm Booking → Dashboard (Bill created but no payment prompt)
```

#### New Flow:
```
Book Apartment → Confirm Booking → Payment Page (Immediate payment required)
                                         ↓
                                  Submit Payment
                                         ↓
                              Payment Submitted Status
                                         ↓
                                  Admin Approves
                                         ↓
                                    Bill Paid
```

### 2. **Image Visibility Fixes**

All apartment images now display correctly with:
- Direct image URL rendering (no complex URL processing)
- Fallback placeholder images if the original image fails to load
- `onerror` handler to show placeholder on image load failure

**Updated Pages:**
- ✅ `Pages/Portal/Book.cshtml` - Apartment listing
- ✅ `Pages/Portal/BookDetails.cshtml` - Booking confirmation
- ✅ `Pages/Portal/Dashboard.cshtml` - Tenant dashboard

### 3. **Booking Details Changes**

**File:** `Pages/Portal/BookDetails.cshtml.cs`

**Key Changes:**
- After booking confirmation, tenant is redirected to payment page
- Bill is created with `PaymentStatus.Unpaid`
- Success message: "Booking confirmed! Please complete your payment."
- Redirects to: `/Portal/Pay?id={billId}`

```csharp
// After creating bill
TempData["SuccessMessage"] = "Booking confirmed! Please complete your payment.";
return RedirectToPage("./Pay", new { id = bill.Id });
```

### 4. **Payment Page Enhancement**

**File:** `Pages/Portal/Pay.cshtml`

**Added:**
- Success message display at the top of the page
- Shows booking confirmation message when redirected from booking

### 5. **Complete User Journey**

#### For Tenants:

1. **Browse Apartments**
   - Go to "Book an Apartment"
   - View available apartments with images
   - See room details, floor, type, and nightly rate

2. **Select Apartment**
   - Click "Book Now" on desired apartment
   - Taken to booking details page for that specific apartment

3. **Confirm Booking**
   - Select check-out date
   - View calculated costs:
     - Number of nights
     - Subtotal
     - Tax (5%)
     - Discount (10% if ≥ 7 days)
     - Total price
   - Click "Confirm Booking"

4. **Make Payment** (NEW!)
   - Automatically redirected to payment page
   - See success message: "Booking confirmed! Please complete your payment."
   - Enter payment details:
     - Cardholder name
     - Card number
     - Expiry date
     - CVV
   - Click "Pay" button

5. **Payment Submitted**
   - Redirected to "My Payments" page
   - See success message: "Payment submitted successfully! Awaiting admin approval."
   - Bill status shows: "Payment Submitted - Pending Approval"

6. **View Dashboard**
   - See apartment image and details
   - See billing status: "PAYMENT SUBMITTED" (blue badge)
   - Message: "Your payment is awaiting admin approval."
   - "View Payment History" button available

7. **After Admin Approval**
   - Bill status changes to "PAID" (green badge)
   - Dashboard shows: "You are all caught up! No pending bills."

#### For Admins:

1. **View Bills Management**
   - Navigate to Bills page
   - See all bills with status badges

2. **Approve Payments**
   - Look for bills with "Payment Submitted - Needs Approval" (blue badge)
   - Click green "Approve" button
   - Confirm approval in popup
   - See success message: "Payment approved for [Month Year] bill."

3. **Bill Updated**
   - Status changes to "Paid" (green badge)
   - Tenant can now see bill as paid

## Technical Details

### Database Schema

**Bill Model Updates:**
- `PaymentStatus` enum field (Unpaid = 0, PaymentSubmitted = 1, Approved = 2)
- Default value: `PaymentStatus.Unpaid`

### Image Rendering

**Before:**
```html
<div style="background-image: url('@apt.ImageUrl');"></div>
```

**After:**
```html
<img src="@apt.ImageUrl" 
     onerror="this.onerror=null; this.src='https://via.placeholder.com/400x200?text=No+Image';">
```

**Benefits:**
- Better browser compatibility
- Automatic fallback if image fails
- Clearer error handling
- Faster rendering

### Routing

**Book Now Button:**
```html
<a asp-page="./BookDetails" asp-route-id="@apt.Id" class="btn btn-primary w-100">
    Book Now <i class="bi bi-calendar-check ms-2"></i>
</a>
```

This correctly passes the apartment ID to the BookDetails page, ensuring the correct apartment is booked.

## Testing Checklist

### Tenant Flow
- [ ] Login as tenant
- [ ] View available apartments - all images visible
- [ ] Click "Book Now" on a specific apartment
- [ ] Verify correct apartment details shown on booking page
- [ ] Select check-out date and view price calculation
- [ ] Click "Confirm Booking"
- [ ] Verify redirect to payment page
- [ ] See success message: "Booking confirmed! Please complete your payment."
- [ ] Enter payment details and submit
- [ ] Verify redirect to "My Payments"
- [ ] See success message: "Payment submitted successfully! Awaiting admin approval."
- [ ] Check bill status shows "Payment Submitted - Pending Approval"
- [ ] View dashboard - see apartment image and "PAYMENT SUBMITTED" status
- [ ] Click "View Payment History" button

### Admin Flow
- [ ] Login as admin
- [ ] Go to Bills Management
- [ ] See bill with "Payment Submitted - Needs Approval" badge
- [ ] Click "Approve" button
- [ ] Confirm approval
- [ ] See success message
- [ ] Verify bill status changed to "Paid"

### Image Visibility
- [ ] All apartment images display on listing page
- [ ] Apartment image displays on booking details page
- [ ] Apartment image displays on tenant dashboard
- [ ] Fallback placeholder shows if image fails to load

## URLs

- **Application:** http://localhost:5022
- **Login:** http://localhost:5022/Account/Login
- **Browse Apartments:** http://localhost:5022/Portal/Book
- **Tenant Dashboard:** http://localhost:5022/Portal/Dashboard
- **My Payments:** http://localhost:5022/Portal/Payments
- **Bills Management (Admin):** http://localhost:5022/Bills

## Notes

- Images use external Unsplash URLs (configured in `DbInitializer.cs`)
- If images don't load, check internet connection
- Fallback placeholders will show if images fail
- Payment is simulated (no real payment gateway)
- Bill is created immediately upon booking confirmation
- Payment must be submitted before admin can approve

## Troubleshooting

**Images not showing:**
- Check browser console for errors
- Verify internet connection (images are from Unsplash)
- Fallback placeholders should appear if images fail

**Wrong apartment being booked:**
- Verify the apartment ID is in the URL: `/Portal/BookDetails/1`
- Check that the correct apartment details are shown on booking page

**Payment not redirecting:**
- Check that bill was created successfully
- Verify bill ID is passed in URL: `/Portal/Pay/1`
- Check browser console for errors
