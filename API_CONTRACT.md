# API contract

Base URL: `http://<server>:5131/api`. The upload paths (`/uploads/...`) are relative to the server root, not to `/api`.
The DTO fields below are taken from the code. Update this file with every endpoint change.

## Headers

| Header | Value |
|---|---|
| `Authorization` | `Bearer <token>`, for everything except login, refresh, logout and the forgot password steps |
| `Accept-Language` | `ar` (default) or `en`: the language of `message` and of every `name` |
| `Content-Type` | `application/json`; the upload is `multipart/form-data` |

## Response

```json
{
  "status": true,
  "statusCode": 200,
  "message": "تمت العملية بنجاح",
  "timestamp": "2026-12-27T15:37:08Z",
  "pagination": { "pageIndex": 1, "pageSize": 20, "totalCount": 45, "hasNextPage": true, "hasPreviousPage": false, "totalPages": 3 },
  "data": {}
}
```

- Business errors (not found 404, bad request 400, conflict 409, wrong file 415) are **HTTP 200** with `status: false` and the real code in `statusCode`. `message` is ready to show.
- An invalid body also has `errors: { "field": ["message"] }`.
- Real HTTP codes: 401 (token missing, expired or closed: refresh it once, then go to login), 403, 429 (too many requests), 500.
- `pagination` comes only when `pageIndex` and `pageSize` were sent; without them the whole list is returned.
- JSON is camelCase. `date` is `yyyy-MM-dd` in Cairo time, `datetime` is ISO 8601 in UTC. `?` means it can be null.
- Money has 2 decimals, quantities 3, unit costs 4.
- POST returns the new `id` in `data`, unless written otherwise. PUT and DELETE return `true`.
- `createdByName` and `createdAt` say who entered the record and when.

## Enums (sent as text)

UnitType: Weight, Piece, Pack · PaymentMethod: Cash, Wallet, Instapay · OfferType: Percent, Price, Bundle · PriceType: Retail, Wholesale, Offer, Manual · Gender: Male, Female · ShortageType: LowStock, NewItem

## Auth

| Method | Route | Body | data |
|---|---|---|---|
| POST | `/Auth/login` | LoginRequestDto | LoginResponseDto |
| POST | `/Auth/reFreshToken` | ReCreateTokenRequestDto | TokenResponseDto (the refresh token stays the same) |
| POST | `/Auth/reVokeToken` | ReCreateTokenRequestDto | bool, log out of this device |
| POST | `/Auth/forgotPassword` | ForgotPasswordDto | true, also for an unknown number |
| POST | `/Auth/verifyOtp` | VerifyOtpDto | true, the code stays usable for the next step |
| POST | `/Auth/resetPassword` | ResetPasswordDto | bool, then log in |
| GET, PUT | `/Auth/me` | PUT: UpdateUserDto | UserDto, or bool |
| POST | `/Auth/changePassword` | ChangePasswordDto | LoginResponseDto: save the new tokens, the old ones stop |
| GET, POST | `/User` | POST: CreateUserDto | [UserDto], or the new id (text) |
| PUT | `/User/{id}/active?value=true\|false` | | bool |

Login and the code endpoints accept 10 requests a minute from one address.
**The code is always 123456 while `Otp:UseFixedCode` is true.** This is for testing only, see the README.

**LoginRequestDto**: `phone`: string, `password`: string

**LoginResponseDto**: `user`: UserDto, `tokenResponse`: TokenResponseDto

**UserDto**: `id`: string, `name`: string, `phoneNumber`: string, `email`: string?, `imageUrl`: string?, `gender`: Gender?, `birthDate`: date?, `age`: int?, `bio`: string?, `lastLoginAt`: datetime?, `isActive`: bool, `roles`: [string]

**TokenResponseDto**: `token`: string, `refreshToken`: string, `refreshTokenExpiresOn`: datetime

**ReCreateTokenRequestDto**: `refreshToken`: string

**ForgotPasswordDto**: `phone`: string

**VerifyOtpDto**: `phone`: string, `code`: string

**ResetPasswordDto**: `phone`: string, `code`: string, `newPassword`: string

**ChangePasswordDto**: `currentPassword`: string, `newPassword`: string

**UpdateUserDto**: `name`: string, `phone`: string, `email`: string?, `imageUrl`: string?, `gender`: Gender?, `birthDate`: date?, `bio`: string?

**CreateUserDto**: `name`: string, `phone`: string, `email`: string?, `imageUrl`: string?, `gender`: Gender?, `birthDate`: date?, `bio`: string?, `password`: string

## Addresses of the logged-in user

| Method | Route | Body | data |
|---|---|---|---|
| GET | `/UserAddress` | | [UserAddressDto], the default first |
| POST | `/UserAddress` | CreateUserAddressDto | int |
| PUT | `/UserAddress/{id}` | CreateUserAddressDto | bool |
| DELETE | `/UserAddress/{id}` | | bool |

- The first address is always the default. Sending `isDefault: true` takes it from the other one, and deleting the default gives it to the newest one left.
- `latitude` and `longitude` are sent together, or not at all.

**UserAddressDto**: `id`: int, `label`: string?, `country`: string, `city`: string, `area`: string?, `description`: string?, `latitude`: number?, `longitude`: number?, `phone`: string?, `isDefault`: bool

**CreateUserAddressDto**: `label`: string?, `country`: string, `city`: string, `area`: string?, `description`: string?, `latitude`: number?, `longitude`: number?, `phone`: string?, `isDefault`: bool

## Upload

`POST /Upload`, multipart field `file`, JPG, PNG or WEBP up to 10 MB. `data` is the path, such as `/uploads/3f2a.jpg`. Send that path in `imageUrl` or `imageUrls`.

`page` in the tables means `search`, `pageIndex` and `pageSize`.

## Categories

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Category` | page | [CategoryDto] |
| GET | `/Category/{id}` | | CategoryDto |
| POST | `/Category` | CreateCategoryDto | int |
| PUT | `/Category/{id}` | CreateCategoryDto | bool |
| DELETE | `/Category/{id}` | | bool |

**CategoryDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?, `description`: string?, `imageUrl`: string?

**CreateCategoryDto**: `nameAr`: string, `nameEn`: string?, `description`: string?, `imageUrl`: string?

## Brands

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Brand` | page | [BrandDto] |
| GET | `/Brand/{id}` | | BrandDto |
| POST | `/Brand` | CreateBrandDto | int |
| PUT | `/Brand/{id}` | CreateBrandDto | bool |
| DELETE | `/Brand/{id}` | | bool |

**BrandDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?, `description`: string?, `imageUrl`: string?

**CreateBrandDto**: `nameAr`: string, `nameEn`: string?, `description`: string?, `imageUrl`: string?

## Units

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Unit` | page | [ProductUnitDto] |
| GET | `/Unit/{id}` | | ProductUnitDto |
| POST | `/Unit` | CreateProductUnitDto | int |
| PUT | `/Unit/{id}` | CreateProductUnitDto | bool |
| DELETE | `/Unit/{id}` | | bool |

- `type`: Weight (sold by amount too), Piece, Pack.

**ProductUnitDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?, `type`: UnitType

**CreateProductUnitDto**: `nameAr`: string, `nameEn`: string?, `type`: UnitType

## Products

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Product` | search, categoryId, brandId, supplierId, isActive, priceReviewNeeded, page | [ProductDto] |
| GET | `/Product/{id}` | | ProductDto |
| POST | `/Product` | CreateProductDto | int |
| PUT | `/Product/{id}` | CreateProductDto | bool |
| DELETE | `/Product/{id}` | | bool |
| GET | `/Product/{id}/priceHistory` | | `[LastPurchaseDto]`, newest first |
| PUT | `/Product/{id}/active?value=true\|false` | | bool |
| PUT | `/Product/{id}/priceReviewed` | | bool, hides the "review the price" mark |

- `packs` are ordered from the smallest. `qtyOfSmaller` counts the smaller pack at `smallerIndex` (its place in the same list), or the base unit when it is null. Send the `id` of a pack that already exists.
- `baseUnitId` can't change after the product is in an invoice.
- `barcode` is a unique 5-digit code. The server gives it when the product is added, and it can't be sent.
- `retailPrice` is per base unit. The retail price of a pack is calculated.
- Wholesale, two ways. With packs: send `wholesalePrice` of the whole pack in `packs`; from one pack up, each unit costs pack price / pack quantity. Without: send `wholesalePrice` per base unit with `wholesaleMinQty`. A pack price wins over the product's.
- In ProductDto, `wholesalePrice`, `wholesaleMinQty` and `wholesaleProfit` describe the smallest wholesale quantity, per base unit. In ProductPackDto they are for the whole pack, and `hasOwnWholesalePrice` tells a typed price from one calculated from a smaller pack.
- `lastPurchaseCost` can be edited. A newer purchase invoice replaces it.
- `search` also matches the barcode, and ignores أ/إ/آ/ا, ة/ه and ى/ي differences.

**ProductDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?, `description`: string?, `categoryId`: int, `categoryName`: string, `brandId`: int?, `brandName`: string?, `supplierId`: int?, `supplierName`: string?, `baseUnitId`: int, `baseUnitName`: string, `baseUnitType`: UnitType, `barcode`: string?, `lastPurchaseCost`: number?, `retailPrice`: number, `wholesalePrice`: number?, `wholesaleMinQty`: number?, `retailProfit`: number?, `wholesaleProfit`: number?, `isActive`: bool, `priceReviewNeeded`: bool, `imageUrls`: [string], `packs`: [ProductPackDto], `offer`: ProductOfferDto?, `lastPurchase`: LastPurchaseDto?

**ProductPackDto**: `id`: int, `unitId`: int, `unitName`: string, `smallerPackId`: int?, `smallerIndex`: int?, `qtyOfSmaller`: number, `baseQuantity`: number, `cost`: number?, `retailPrice`: number, `wholesalePrice`: number?, `wholesaleProfit`: number?, `hasOwnWholesalePrice`: bool

**ProductOfferDto**: `id`: int, `name`: string, `unitPrice`: number, `endsAt`: date

**LastPurchaseDto**: `purchaseInvoiceId`: int, `invoiceDate`: date, `supplierName`: string?, `unitCost`: number, `quantity`: number, `unitName`: string, `unitPrice`: number, `invoiceDiscount`: number

**CreateProductDto**: `nameAr`: string, `nameEn`: string?, `description`: string?, `categoryId`: int, `brandId`: int?, `supplierId`: int?, `baseUnitId`: int, `lastPurchaseCost`: number?, `retailPrice`: number, `wholesalePrice`: number?, `wholesaleMinQty`: number?, `isActive`: bool, `imageUrls`: [string], `packs`: [CreateProductPackDto]

**CreateProductPackDto**: `unitId`: int, `qtyOfSmaller`: number, `smallerIndex`: int?, `wholesalePrice`: number?

## Suppliers

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Supplier` | page | [SupplierDto] |
| GET | `/Supplier/{id}` | | SupplierDto |
| POST | `/Supplier` | CreateSupplierDto | int |
| PUT | `/Supplier/{id}` | CreateSupplierDto | bool |
| DELETE | `/Supplier/{id}` | | bool |

**SupplierDto**: `id`: int, `name`: string, `phone`: string?, `notes`: string?, `invoicesTotal`: number, `paidTotal`: number, `returnsTotal`: number, `refundsTotal`: number, `remaining`: number

**CreateSupplierDto**: `name`: string, `phone`: string?, `notes`: string?

## Purchase invoices

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/PurchaseInvoice` | supplierId, from, to, page | [PurchaseInvoiceDto] |
| GET | `/PurchaseInvoice/{id}` | | PurchaseInvoiceDto |
| POST | `/PurchaseInvoice` | CreatePurchaseInvoiceDto | SavePurchaseResultDto |
| PUT | `/PurchaseInvoice/{id}` | CreatePurchaseInvoiceDto | SavePurchaseResultDto |
| DELETE | `/PurchaseInvoice/{id}` | | bool |

- POST and PUT answer `SavePurchaseResultDto`. `costAlerts` lists products whose cost went up: offer to review their price.
- `prices` in a line saves new selling prices with the invoice. Leave out what doesn't change. When the new prices cover the cost, the product isn't in `costAlerts`.
- `paidAmount` and `paymentMethod` work only in POST, they save a first payment. Later payments use SupplierPayment.
- Money left requires `supplierId`. An opening balance has `isOpeningBalance: true`, `openingTotal`, and no items; it isn't counted in the month's purchases.
- `unitPrice` is per the chosen pack, or per base unit when `productPackId` is null. The discount doesn't change the product's cost.
- An invoice with returns can't be deleted. Deleting an invoice deletes its payments.

**PurchaseInvoiceDto**: `id`: int, `supplierId`: int?, `supplierName`: string?, `invoiceDate`: date, `summary`: string, `discountAmount`: number, `total`: number, `paidAmount`: number, `returnedAmount`: number, `refundedAmount`: number, `remaining`: number, `isOpeningBalance`: bool, `notes`: string?, `items`: [PurchaseLineDto], `imageUrls`: [string], `createdByName`: string?, `createdAt`: datetime?

**PurchaseLineDto**: `id`: int, `productId`: int, `productName`: string, `productPackId`: int?, `unitName`: string, `quantity`: number, `unitPrice`: number, `baseQuantity`: number, `baseUnitCost`: number?, `lineTotal`: number, `expiryDate`: date?

**CreatePurchaseInvoiceDto**: `supplierId`: int?, `invoiceDate`: date?, `discountAmount`: number, `isOpeningBalance`: bool, `openingTotal`: number, `paidAmount`: number, `paymentMethod`: PaymentMethod, `notes`: string?, `items`: [CreatePurchaseLineDto], `imageUrls`: [string]

**CreatePurchaseLineDto**: `productId`: int, `productPackId`: int?, `quantity`: number, `unitPrice`: number, `expiryDate`: date?, `prices`: UpdatePricesDto?

**UpdatePricesDto**: `retailPrice`: number?, `wholesalePrice`: number?, `packs`: [UpdatePackPriceDto]

**UpdatePackPriceDto**: `id`: int, `wholesalePrice`: number

**SavePurchaseResultDto**: `id`: int, `costAlerts`: [CostAlertDto]

**CostAlertDto**: `productId`: int, `productName`: string, `oldCost`: number, `newCost`: number, `retailPrice`: number

## Supplier payments

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/SupplierPayment` | supplierId, purchaseInvoiceId, from, to, page | [SupplierPaymentDto] |
| GET | `/SupplierPayment/{id}` | | SupplierPaymentDto |
| POST | `/SupplierPayment` | CreateSupplierPaymentDto | int |
| PUT | `/SupplierPayment/{id}` | CreateSupplierPaymentDto | bool |
| DELETE | `/SupplierPayment/{id}` | | bool |

- With `purchaseInvoiceId` the payment lowers that order and the supplier's total. With only `supplierId` it lowers the supplier's total.

**SupplierPaymentDto**: `id`: int, `supplierId`: int?, `supplierName`: string?, `purchaseInvoiceId`: int?, `purchaseInvoiceDate`: date?, `amount`: number, `method`: PaymentMethod, `paidAt`: date, `details`: string?, `createdByName`: string?, `createdAt`: datetime?

**CreateSupplierPaymentDto**: `supplierId`: int?, `purchaseInvoiceId`: int?, `amount`: number, `method`: PaymentMethod, `paidAt`: date?, `details`: string?

## Purchase returns

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/PurchaseReturn` | supplierId, purchaseInvoiceId, from, to, page | [PurchaseReturnDto] |
| GET | `/PurchaseReturn/{id}` | | PurchaseReturnDto |
| POST | `/PurchaseReturn` | CreatePurchaseReturnDto | int |
| PUT | `/PurchaseReturn/{id}` | CreatePurchaseReturnDto | bool |
| DELETE | `/PurchaseReturn/{id}` | | bool |

- `refundAmount` is money the supplier gave back; the rest lowers what is owed. `refundMethod` is required when `refundAmount` > 0.

**PurchaseReturnDto**: `id`: int, `supplierId`: int?, `supplierName`: string?, `purchaseInvoiceId`: int?, `purchaseInvoiceDate`: date?, `returnDate`: date, `total`: number, `refundAmount`: number, `refundMethod`: PaymentMethod?, `notes`: string?, `items`: [PurchaseLineDto], `createdByName`: string?, `createdAt`: datetime?

**CreatePurchaseReturnDto**: `supplierId`: int?, `purchaseInvoiceId`: int?, `returnDate`: date?, `refundAmount`: number, `refundMethod`: PaymentMethod?, `notes`: string?, `items`: [CreatePurchaseLineDto]

## Daily sales

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/DailySale` | from, to, page | [DailySaleDto] |
| GET | `/DailySale/{id}` | | DailySaleDto |
| POST | `/DailySale` | CreateDailySaleDto | int |
| DELETE | `/DailySale/{id}` | | bool |

- One row per day. POST for a day that has a row updates it, so there is no PUT.

**DailySaleDto**: `id`: int, `saleDate`: date, `cashAmount`: number, `walletAmount`: number, `instapayAmount`: number, `total`: number, `notes`: string?, `createdByName`: string?, `createdAt`: datetime?

**CreateDailySaleDto**: `saleDate`: date?, `cashAmount`: number, `walletAmount`: number, `instapayAmount`: number, `notes`: string?

## Expense types

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/ExpenseType` | page | [ExpenseTypeDto] |
| GET | `/ExpenseType/{id}` | | ExpenseTypeDto |
| POST | `/ExpenseType` | CreateExpenseTypeDto | int |
| PUT | `/ExpenseType/{id}` | CreateExpenseTypeDto | bool |
| DELETE | `/ExpenseType/{id}` | | bool |

**ExpenseTypeDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?

**CreateExpenseTypeDto**: `nameAr`: string, `nameEn`: string?

## Expenses

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Expense` | expenseTypeId, workerId, from, to, page | [ExpenseDto] |
| GET | `/Expense/{id}` | | ExpenseDto |
| POST | `/Expense` | CreateExpenseDto | int |
| PUT | `/Expense/{id}` | CreateExpenseDto | bool |
| DELETE | `/Expense/{id}` | | bool |

- A salary: `workerId` with the full `amount` and `advanceDeducted`. The worker receives `netPaid` = amount - advanceDeducted.

**ExpenseDto**: `id`: int, `expenseTypeId`: int, `expenseTypeName`: string, `amount`: number, `expenseDate`: date, `workerId`: int?, `workerName`: string?, `advanceDeducted`: number, `netPaid`: number, `notes`: string?, `createdByName`: string?, `createdAt`: datetime?

**CreateExpenseDto**: `expenseTypeId`: int, `amount`: number, `expenseDate`: date?, `workerId`: int?, `advanceDeducted`: number, `notes`: string?

## Workers

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Worker` | isActive, page | [WorkerDto] |
| GET | `/Worker/{id}` | | WorkerDto |
| POST | `/Worker` | CreateWorkerDto | int |
| PUT | `/Worker/{id}` | CreateWorkerDto | bool |
| DELETE | `/Worker/{id}` | | bool |

**WorkerDto**: `id`: int, `name`: string, `salary`: number?, `isActive`: bool, `advancesTotal`: number, `deductedTotal`: number, `advancesRemaining`: number

**CreateWorkerDto**: `name`: string, `salary`: number?, `isActive`: bool

## Worker advances

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/WorkerAdvance` | workerId, from, to, page | [WorkerAdvanceDto] |
| GET | `/WorkerAdvance/{id}` | | WorkerAdvanceDto |
| POST | `/WorkerAdvance` | CreateWorkerAdvanceDto | int |
| PUT | `/WorkerAdvance/{id}` | CreateWorkerAdvanceDto | bool |
| DELETE | `/WorkerAdvance/{id}` | | bool |

- An advance already deducted from a salary can't be lowered below what was deducted, or deleted.

**WorkerAdvanceDto**: `id`: int, `workerId`: int, `workerName`: string, `amount`: number, `advanceDate`: date, `notes`: string?, `createdByName`: string?, `createdAt`: datetime?

**CreateWorkerAdvanceDto**: `workerId`: int, `amount`: number, `advanceDate`: date?, `notes`: string?

## Owner withdrawals

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/OwnerWithdrawal` | from, to, page | [OwnerWithdrawalDto] |
| GET | `/OwnerWithdrawal/{id}` | | OwnerWithdrawalDto |
| POST | `/OwnerWithdrawal` | CreateOwnerWithdrawalDto | int |
| PUT | `/OwnerWithdrawal/{id}` | CreateOwnerWithdrawalDto | bool |
| DELETE | `/OwnerWithdrawal/{id}` | | bool |

**OwnerWithdrawalDto**: `id`: int, `amount`: number, `withdrawalDate`: date, `notes`: string?, `createdByName`: string?, `createdAt`: datetime?

**CreateOwnerWithdrawalDto**: `amount`: number, `withdrawalDate`: date?, `notes`: string?

## Offers

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Offer` | onlyRunning, page | [OfferDto] |
| GET | `/Offer/{id}` | | OfferDto |
| POST | `/Offer` | CreateOfferDto | int |
| PUT | `/Offer/{id}` | CreateOfferDto | bool |
| DELETE | `/Offer/{id}` | | bool |
| PUT | `/Offer/{id}/active?value=true\|false` | | bool |

- Percent: `discountPercent` and one item. Price: `price` per base unit and one item. Bundle: `price` for the whole bundle and two items or more, each with `baseQuantity`.
- `state`: Running, Scheduled, Ended, Stopped. `isBelowCost` is a warning, not an error.

**OfferDto**: `id`: int, `name`: string, `nameAr`: string, `nameEn`: string?, `type`: OfferType, `discountPercent`: number?, `price`: number?, `startsAt`: date, `endsAt`: date, `isActive`: bool, `state`: string, `normalPrice`: number, `offerPrice`: number, `cost`: number?, `isBelowCost`: bool, `items`: [OfferItemDto]

**OfferItemDto**: `productId`: int, `productName`: string, `unitName`: string, `baseQuantity`: number, `retailPrice`: number, `lastPurchaseCost`: number?

**CreateOfferDto**: `nameAr`: string, `nameEn`: string?, `type`: OfferType, `discountPercent`: number?, `price`: number?, `startsAt`: date?, `endsAt`: date?, `isActive`: bool, `items`: [CreateOfferItemDto]

**CreateOfferItemDto**: `productId`: int, `baseQuantity`: number

## Customer invoices

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/CustomerInvoice` | from, to, page | [CustomerInvoiceDto] |
| GET | `/CustomerInvoice/{id}` | | CustomerInvoiceDto |
| POST | `/CustomerInvoice` | CreateCustomerInvoiceDto | int |
| DELETE | `/CustomerInvoice/{id}` | | bool |
| POST | `/CustomerInvoice/quote` | CreateCustomerInvoiceDto | CustomerInvoiceDto, prices it without saving |

- Every line is `offerId` + `quantity` (a bundle), or `productId` with **one** of `quantity` (of `productPackId`, or of the base unit) or `amount` in pounds (weight products only).
- The server picks the lowest price. `manualUnitPrice` replaces it.
- No PUT: names and prices are frozen when it is saved. It doesn't touch the daily sales.

**CustomerInvoiceDto**: `id`: int, `invoiceNumber`: int, `invoiceDate`: date, `customerName`: string?, `subtotal`: number, `discountAmount`: number, `total`: number, `isBelowCost`: bool, `items`: [CustomerLineDto], `createdByName`: string?, `createdAt`: datetime?

**CustomerLineDto**: `id`: int, `productId`: int?, `offerId`: int?, `itemName`: string, `unitName`: string, `quantity`: number, `baseQuantity`: number, `unitPrice`: number, `priceType`: PriceType, `lineTotal`: number, `isBelowCost`: bool

**CreateCustomerInvoiceDto**: `invoiceDate`: date?, `customerName`: string?, `discountAmount`: number, `items`: [CreateCustomerLineDto]

**CreateCustomerLineDto**: `productId`: int?, `productPackId`: int?, `offerId`: int?, `quantity`: number?, `amount`: number?, `manualUnitPrice`: number?

## Shortages

| Method | Route | Body or query | data |
|---|---|---|---|
| GET | `/Shortage` | type, resolved (default false), page | [ShortageDto] |
| GET | `/Shortage/{id}` | | ShortageDto |
| POST | `/Shortage` | CreateShortageDto | int |
| PUT | `/Shortage/{id}` | CreateShortageDto | bool |
| DELETE | `/Shortage/{id}` | | bool |
| PUT | `/Shortage/{id}/resolved?value=true\|false` | | bool |

- LowStock needs `productId`; NewItem needs `itemName`. Buying the product in a purchase invoice resolves its shortage.

**ShortageDto**: `id`: int, `type`: ShortageType, `productId`: int?, `name`: string, `itemName`: string?, `quantity`: number?, `unitId`: int?, `unitName`: string?, `supplierId`: int?, `supplierName`: string?, `notes`: string?, `resolvedByInvoiceId`: int?, `resolvedAt`: datetime?, `createdByName`: string?, `createdAt`: datetime?

**CreateShortageDto**: `type`: ShortageType, `productId`: int?, `itemName`: string?, `quantity`: number?, `unitId`: int?, `supplierId`: int?, `notes`: string?

## Settings

GET and PUT `/ShopSetting` with ShopSettingDto. `shopName`, `phone` and `address` are printed on the customer invoice.

**ShopSettingDto**: `shopName`: string, `phone`: string?, `address`: string?, `expiryAlertDays`: int

## Reports

Without `from` and `to` a report covers the current month.

| Method | Route | Query | data |
|---|---|---|---|
| GET | `/Report/home` | | HomeDto |
| GET | `/Report/summary` | from, to | SummaryDto |
| GET | `/Report/periods` | from, to, byMonth | [PeriodRowDto] |
| GET | `/Report/suppliers` | from, to | [SupplierReportDto] |
| GET | `/Report/workers` | from, to | [WorkerReportDto] |
| GET | `/Report/expiring` | | [ExpiringItemDto] |
| PUT | `/Report/expiring/{id}/handled` | | bool, hides the item |

`profit` = sales - (purchases - returns) - expenses. It is an estimate, because stock isn't counted. Withdrawals and supplier payments don't change it.

**HomeDto**: `today`: date, `shopName`: string, `todaySalesRecorded`: bool, `todaySummary`: SummaryDto, `monthSummary`: SummaryDto, `lastDays`: [PeriodRowDto], `suppliersRemaining`: number, `openShortages`: int, `expiringItems`: int, `priceReviews`: int, `runningOffers`: int

**SummaryDto**: `from`: date, `to`: date, `salesCash`: number, `salesWallet`: number, `salesInstapay`: number, `sales`: number, `purchases`: number, `returns`: number, `expenses`: number, `profit`: number, `withdrawals`: number, `advances`: number, `supplierPayments`: number, `expensesByType`: [NamedAmountDto]

**NamedAmountDto**: `id`: int, `name`: string, `amount`: number

**PeriodRowDto**: `date`: date, `sales`: number, `purchases`: number, `returns`: number, `expenses`: number, `profit`: number

**SupplierReportDto**: `supplierId`: int, `supplierName`: string, `purchases`: number, `returns`: number, `paid`: number, `remaining`: number

**WorkerReportDto**: `workerId`: int, `workerName`: string, `salaries`: number, `advances`: number, `deducted`: number, `advancesRemaining`: number

**ExpiringItemDto**: `id`: int, `productId`: int, `productName`: string, `expiryDate`: date, `daysLeft`: int, `quantity`: number, `unitName`: string, `purchaseInvoiceId`: int, `purchaseDate`: date, `supplierName`: string?
