# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-01-11

### Added
- Initial release of SOAP Order Management Service
- Four main operations:
  - `CreateOrder`: Create new orders with client, products, and address
  - `CalculateOrderTotal`: Calculate order totals with taxes, discounts, and shipping
  - `UpdateOrderStatus`: Update order status with validation of state transitions
  - `GetOrderDetails`: Retrieve complete order information
- MongoDB integration for data persistence
- Comprehensive input validation and error handling
- SOAP 1.1 with BasicHttpBinding support
- WSDL generation for service metadata
- Health check for MongoDB connection validation
- Business rules implementation:
  - 16% tax rate on subtotal
  - 10% discount for orders over $1,000
  - Fixed $50 shipping cost
  - Order status transitions (CREATED → PAID → SHIPPED → DELIVERED)
- Docker support with multi-stage builds
- Environment-specific configuration files
- Postman testing guide

### Technical Details
- .NET 8.0
- CoreWCF 1.3.0
- MongoDB Driver 2.28.0
- SOAP 1.1 protocol
- BasicHttpBinding

### Security
- Input validation for all operations
- Overflow protection for financial calculations
- Status transition validation
- Environment-based exception detail configuration
