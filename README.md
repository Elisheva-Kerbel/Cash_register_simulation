# Retail Management System (Cash Register Simulation)

A desktop system for running a store, with a cashier screen and a manager screen. Listed on my CV as "Retail Management System".

## Features
- Cashier: build an order, apply quantity deals and club member deals, update stock, show the total
- Manager: add, view, update and delete customers, products and sales, with search and filtering
- Hebrew user interface

## Architecture
Layered solution with the layers separated by interfaces:

| Project | Role |
|---|---|
| `UI` | Windows Forms screens |
| `BL` | Business logic: orders, pricing, deals |
| `DalFacade` | Data access interfaces and data objects |
| `DalList` | In-memory data source |
| `DalXml` | XML file data source |

The data source is chosen in `Solution/xml/dal-config.xml`, so it can be replaced without changing the business logic.

## Tech
C#, .NET 8, Windows Forms, LINQ, XML.

## Running
Open `Solution/Solution.sln` in Visual Studio and run the `UI` project.
