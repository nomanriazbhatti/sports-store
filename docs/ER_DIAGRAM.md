# Entity-Relationship Diagram — ArenaFit

```mermaid
erDiagram
    ApplicationUser {
        string Id PK
        string FullName
        string Email
        datetime CreatedAtUtc
        bool IsActive
    }
    CustomerProfile {
        string UserId PK, FK
        string PhoneNumber
        datetime DateOfBirth
        int Gender
        string FavouriteSport
    }
    Address {
        int Id PK
        string UserId FK
        string Label
        string RecipientName
        string PhoneNumber
        string AddressLine1
        string AddressLine2
        string City
        int Province
        string PostalCode
        bool IsDefault
    }
    Category {
        int Id PK
        string Name UK
        string Slug UK
        string Description
        int ParentCategoryId FK
        bool IsActive
    }
    Brand {
        int Id PK
        string Name UK
        bool IsActive
    }
    Product {
        int Id PK
        string Name
        string Slug UK
        string Description
        int CategoryId FK
        int BrandId FK
        decimal BasePrice
        string PrimaryImagePath
        int GoalTag
        bool IsActive
        datetime CreatedAtUtc
    }
    ProductImage {
        int Id PK
        int ProductId FK
        string ImagePath
        int SortOrder
    }
    ProductVariant {
        int Id PK
        int ProductId FK
        string Sku UK
        string VariantLabel
        decimal PriceOverride
        int StockQuantity
        bool IsActive
        bytes RowVersion
    }
    Cart {
        int Id PK
        string UserId UK, FK
        datetime UpdatedAtUtc
    }
    CartItem {
        int Id PK
        int CartId FK
        int ProductVariantId FK
        int Quantity
    }
    Order {
        int Id PK
        string OrderNumber UK
        string UserId FK
        int Status
        datetime PlacedAtUtc
        decimal SubTotal
        decimal DeliveryFee
        decimal TotalAmount
        string RecipientName
        string Phone
        string Line1
        string City
        int Province
        string CustomerNote
        datetime CancelledAtUtc
        string CancellationReason
    }
    OrderItem {
        int Id PK
        int OrderId FK
        int ProductVariantId FK
        string ProductNameSnapshot
        string VariantLabelSnapshot
        decimal UnitPrice
        int Quantity
        decimal LineTotal
    }
    Payment {
        int Id PK
        int OrderId UK, FK
        int Method
        int Status
        decimal Amount
        datetime PaidAtUtc
    }
    OrderStatusHistory {
        int Id PK
        int OrderId FK
        int FromStatus
        int ToStatus
        datetime ChangedAtUtc
        string ChangedByUserId FK
        string Note
    }
    Review {
        int Id PK
        int ProductId FK
        string UserId FK
        int Rating
        string Title
        string Comment
        datetime CreatedAtUtc
        bool IsApproved
    }
    StockMovement {
        int Id PK
        int ProductVariantId FK
        int QuantityChange
        int Reason
        int OrderId FK
        datetime CreatedAtUtc
        string CreatedByUserId FK
    }

    ApplicationUser ||--o| CustomerProfile : has
    ApplicationUser ||--o{ Address : owns
    ApplicationUser ||--o| Cart : owns
    ApplicationUser ||--o{ Order : places
    ApplicationUser ||--o{ Review : writes

    Category ||--o{ Category : parent_of
    Category ||--o{ Product : contains
    Brand ||--o{ Product : manufactures

    Product ||--o{ ProductImage : has
    Product ||--o{ ProductVariant : has
    Product ||--o{ Review : receives

    Cart ||--o{ CartItem : contains
    ProductVariant ||--o{ CartItem : in
    ProductVariant ||--o{ OrderItem : ordered_as
    ProductVariant ||--o{ StockMovement : tracks

    Order ||--o{ OrderItem : contains
    Order ||--|| Payment : paid_via
    Order ||--o{ OrderStatusHistory : logs
    Order ||--o{ StockMovement : references
```
