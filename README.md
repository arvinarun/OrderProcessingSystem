# Order Processing System

A Windows Forms desktop application developed in C# for managing items, creating customer orders, and generating reports. The application uses Microsoft SQL Server for data storage and SAP Crystal Reports for reporting.

Developed as part of the Diploma in Software Engineering GUI Coursework (26.1F).

## Features

### User Authentication

- User registration with input validation.
- Secure password hashing using PBKDF2.
- Login authentication and credential verification.
- Logout functionality.

### Item Management

- Add new items with item names and unit prices.
- Automatic item code generation (e.g., `IT001`, `IT002`).
- Search items by item code or item name.
- Display existing items in a read-only table.
- Input validation and duplicate prevention.

### Order Management

- Create orders containing multiple items.
- Select items from the existing item catalogue.
- Specify item quantities.
- Automatically calculate line totals and overall order totals.
- Combine quantities when the same item is added more than once.
- Automatically generate order IDs (e.g., `OR001`).
- Save orders and their details using SQL transactions.

### Order Viewing

- View previously saved orders.
- Display order information and corresponding item details.
- Select multiple orders to view their details together.

### Reports

The application includes three Crystal Reports:

1. **Item Details Report** - Displays the available items and their prices.
2. **Order Information Report** - Displays saved orders, including order dates, customer names, and total amounts.
3. **Customer Bill Report** - Generates a detailed bill for a selected order, including its items, quantities, prices, and total amount.

## Technologies Used

| Technology | Purpose |
| --- | --- |
| C# | Application development |
| Windows Forms | Graphical user interface |
| .NET Framework 4.8 | Application framework |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity |
| SAP Crystal Reports for Visual Studio | Report generation |
| Visual Studio 2026 | Development environment |
| Git & GitHub | Version control |

## Project Structure

```text
OrderProcessingSystem/
│
├── Data/
│   └── DatabaseConnection.cs
│
├── Database/
│   └── SQL scripts
│
├── Forms/
│   ├── FrmLogin.cs
│   ├── FrmRegister.cs
│   ├── FrmMain.cs
│   ├── FrmItemManagement.cs
│   ├── FrmOrderManagement.cs
│   ├── FrmViewOrders.cs
│   ├── FrmItemReport.cs
│   ├── FrmOrderReport.cs
│   └── FrmCustomerBill.cs
│
├── Models/
│
├── Reports/
│   ├── RptItemDetails.rpt
│   ├── RptOrderInformation.rpt
│   ├── RptCustomerBill.rpt
│   └── ReportDataSet.xsd
│
├── Properties/
│
├── App.config
├── Program.cs
├── OrderProcessingSystem.csproj
└── README.md
```

## Database Design

The application uses a SQL Server database named `OrderProcessingDB`, consisting of four main tables:

| Table | Description |
| --- | --- |
| Users | Stores registered user accounts and password hashes. |
| Items | Stores item codes, names, and unit prices. |
| Orders | Stores customer order information and total amounts. |
| OrderDetails | Stores the individual items belonging to each order. |

### Relationships

- One order can contain multiple order details.
- One item can appear in multiple orders.
- `OrderDetails` connects `Orders` and `Items` through foreign keys.

Additional database features include:

- Automatically generated item codes using a SQL Server sequence and default constraint.
- Computed line totals based on unit price and quantity.
- Constraints to maintain data integrity.
- Stored unit-price values in order details to preserve the price at the time of ordering.

## Installation and Setup

### Prerequisites

Install the following software and components:

- Visual Studio 2026.
- .NET Framework 4.8 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).
- SAP Crystal Reports for Visual Studio 13 SP39.

### 1. Clone the Repository

```bash
git clone https://github.com/arvinarun/OrderProcessingSystem.git
```

Open the project in Visual Studio using the solution or project file.

### 2. Create the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Execute the SQL scripts provided in the `Database` folder to create the database, tables, constraints, and item-code generation objects.
4. Ensure the database is named `OrderProcessingDB`.

### 3. Configure the Database Connection

Open `App.config` and update the connection string to match your SQL Server instance:

```xml
<connectionStrings>
    <add name="DBConnection"
         connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=OrderProcessingDB;Integrated Security=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace `YOUR_SERVER_NAME` with the name of your SQL Server instance.

The application uses Windows Authentication. Ensure the Windows account running the application has the necessary database permissions.

### 4. Configure Crystal Reports

Install the required SAP Crystal Reports for Visual Studio components.

Ensure the Crystal Reports version and runtime components are compatible with the project before building and running the application.

### 5. Build and Run

1. Open the project in Visual Studio.
2. Restore or resolve any required project references.
3. Build the solution.
4. Run the application.

The application starts at the login screen. New users can register before logging in.

## Technical Implementation

- **Database access:** ADO.NET with parameterised SQL commands.
- **Authentication:** Passwords are hashed before being stored in the database.
- **Order processing:** SQL transactions ensure that an order and its associated details are saved together.
- **Calculations:** Line totals are calculated by SQL Server, while the application calculates the overall order total.
- **Reporting:** C# retrieves report data into `DataTable` objects and supplies them to Crystal Reports using `SetDataSource()`.
- **Interface:** An MDI (Multiple Document Interface) main form provides access to the application's different modules.

## Development Status

**Core development and functional testing completed.**

The application includes user authentication, item management, multi-item order processing, order viewing, and all three required reports.

Further checks and refinements may be carried out as needed.

## Author

Arvin Arun Roy

Diploma in Software Engineering - 26.1F
