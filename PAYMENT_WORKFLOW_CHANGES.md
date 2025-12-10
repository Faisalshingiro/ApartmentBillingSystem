# Payment Workflow & Image Visibility Updates

## Overview
This document describes the changes made to implement a new payment approval workflow and fix image visibility issues on the tenant side.

## Changes Summary

### 1. Payment Approval Workflow

#### New Payment Status System
- **Added `PaymentStatus` enum** to `Models/Bill.cs`:
  - `Unpaid` (0) - Bill has not been paid
  - `PaymentSubmitted` (1) - Tenant has submitted payment, awaiting admin approval
  - `Approved` (2) - Admin has approved the payment

#### Workflow Process
1. **Tenant submits payment** via the Pay page
2. Payment is recorded in the database with status `PaymentSubmitted`
3. **Admin reviews** the payment in the Bills management page
4. **Admin approves** the payment by clicking the "Approve" button
5. Bill status changes to `Approved` and `IsPaid` is set to true

### 2. Updated Pages

#### Tenant Side

**Dashboard (`Pages/Portal/Dashboard.cshtml`)**
- Shows payment status with color-coded badges:
  - Green: Paid/Approved
  - Blue: Payment Submitted (awaiting approval)
  - Red: Unpaid
- Added "View Payment History" button for all payment states
- Shows appropriate messages based on payment status

**Payments Page (`Pages/Portal/Payments.cshtml`)**
- Added success message display after payment submission
- Updated status badges to show "Payment Submitted - Pending Approval"
- Disabled "Pay Now" button when payment is submitted
- Shows "Awaiting Approval" button for submitted payments

**Pay Page (`Pages/Portal/Pay.cshtml.cs`)**
- Changed payment submission to set `PaymentStatus = PaymentSubmitted`
- Redirects to Payments page after submission (instead of Dashboard)
- Shows success message: "Payment submitted successfully! Awaiting admin approval."

#### Admin Side

**Bills Index (`Pages/Bills/Index.cshtml`)**
- Added "Approve" button for bills with `PaymentSubmitted` status
- Updated status badges to show "Payment Submitted - Needs Approval"
- Added success message display after approval

**Bills Index Model (`Pages/Bills/Index.cshtml.cs`)**
- Added `OnPostApprovePaymentAsync` handler method
- Approves payment by:
  - Setting `PaymentStatus = Approved`
  - Setting `IsPaid = true`
  - Setting `PaymentDate = DateTime.Now`

### 3. Image Visibility Fixes

Fixed image rendering on all tenant pages to properly handle both absolute URLs and relative paths:

**Updated Pages:**
- `Pages/Portal/Dashboard.cshtml` - Apartment image on dashboard
- `Pages/Portal/Book.cshtml` - Apartment listing images
- `Pages/Portal/BookDetails.cshtml` - Booking details image

**Fix Applied:**
```csharp
var imageUrl = apt.ImageUrl.StartsWith("http") 
    ? apt.ImageUrl 
    : Url.Content("~/" + apt.ImageUrl.TrimStart('/'));
```

This ensures:
- External URLs (starting with "http") are used as-is
- Relative paths are properly converted to application-relative paths
- Images display correctly regardless of URL format

### 4. Database Changes

**Migration:** `AddPaymentStatusToBill`
- Added `PaymentStatus` column to `Bills` table
- Default value: `Unpaid` (0)

**To apply migration:**
```bash
dotnet ef database update
```

## User Experience Flow

### Tenant Flow
1. Tenant logs in and views dashboard
2. Sees unpaid bill with "Pay Now" button
3. Clicks "Pay Now" and enters payment details
4. Submits payment
5. Sees success message and redirected to "My Payments"
6. Bill shows status "Payment Submitted - Pending Approval"
7. "View Payment History" button available on dashboard
8. After admin approval, bill shows as "Paid"

### Admin Flow
1. Admin views Bills management page
2. Sees bills with status "Payment Submitted - Needs Approval"
3. Clicks "Approve" button for submitted payment
4. Confirms approval in popup
5. Payment is approved and bill marked as paid
6. Success message displayed
7. Tenant can now see bill as "Paid"

## Benefits

1. **Better Payment Tracking**: Clear distinction between submitted and approved payments
2. **Admin Control**: Admins can verify payments before marking bills as paid
3. **Transparency**: Tenants can see when their payment is pending approval
4. **Audit Trail**: Payment submission and approval are tracked separately
5. **Fixed Images**: All apartment images now display correctly on tenant pages

## Testing Checklist

- [ ] Tenant can submit payment
- [ ] Payment shows as "Submitted" on tenant side
- [ ] Admin sees "Approve" button for submitted payments
- [ ] Admin can approve payment
- [ ] Bill shows as "Paid" after approval
- [ ] Images display correctly on all tenant pages
- [ ] Success messages appear appropriately
- [ ] "View Payment History" button works correctly

## Notes

- The `IsPaid` field is still used for backward compatibility
- Both `IsPaid` and `PaymentStatus == Approved` indicate a paid bill
- Images work with both external URLs and relative paths
- All changes are backward compatible with existing data
