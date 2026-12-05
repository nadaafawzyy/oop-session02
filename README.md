# OOP 02 – Smart Delivery Management System (Refactor)

An extension of Assignment 1. `Shipment` and `DeliveryCenter` are refactored from structs into **classes**, and the project now supports multiple shipment types through **inheritance**. `DeliveryAddress` stays a struct because it is a value object. All Assignment 1 functionality is kept.

## Class Hierarchy
```
Shipment
├── StandardShipment
├── ExpressShipment
└── InternationalShipment
```

## Features

### Shipment (base class)
- Properties: `TrackingCode`, `Description`, `Weight`, `DeliveryFee`, `Destination`
- All validation rules from Assignment 1
- Constructor overloading, `UpdateDeliveryFee()`, `PrintShipment()`
- `EstimatedCost`: `DeliveryFee + (Weight × 5)` (virtual so child classes can override it)

### StandardShipment
- No extra properties
- Constructor uses **constructor chaining** (`: base(...)`)

### ExpressShipment
- Extra property: `ExtraFee` (must be >= 0)
- Overrides `EstimatedCost`: `DeliveryFee + (Weight × 5) + ExtraFee`

### InternationalShipment
- Extra properties:
  - `DestinationCountry` (not null, empty, or whitespace)
  - `CustomsFee` (must be >= 0)
- Overrides `EstimatedCost`: `DeliveryFee + (Weight × 5) + CustomsFee`

### DeliveryCenter (class)
- Members: `CenterName` and a private `Shipment[]` array (up to **20 shipments**)
- Integer indexer and string (tracking code) indexer from Assignment 1
- `AddShipment()` from Assignment 1
- `RemoveShipment(trackingCode)` removes the shipment and returns `true`, otherwise `false`
- `PrintAllShipments()` prints all stored shipments

### DeliveryAddress (struct)
- Unchanged from Assignment 1

## Program Flow (Main)
1. Create a `DeliveryCenter` and read its name
2. Read data and create one `StandardShipment`, one `ExpressShipment`, and one `InternationalShipment`
3. Add the shipments to the center
4. Print all shipments
5. Search for a shipment by tracking code using the indexer
6. Remove one shipment by tracking code
7. Print the remaining shipments

## Concepts Practiced
- Classes vs structs
- Inheritance
- Constructor chaining
- Method/property overriding (`virtual` / `override`)
- Access modifiers
- Class relationships
- Code reuse and refactoring

## Author
Nada Fawzy Younis
