# SOAP Order Service - Order Management

SOAP service for order management with status and business rules, implemented with .NET 8 and CoreWCF.

**Version:** 1.0.0

## Technologies

- .NET 8.0
- CoreWCF 1.3.0
- MongoDB Driver 2.28.0
- SOAP 1.1
- BasicHttpBinding

## Service Operations

### 1. CreateOrder

Creates a new order.

**Request:**

- `ClientId`: Client ID
- `Products`: List of products (ProductId, Quantity, UnitPrice)
- `Address`: Delivery address

**Response:**

- `OrderId`: ID of the created order
- `Status`: Initial status (CREATED)
- `CreatedDate`: Creation date

### 2. CalculateOrderTotal

Calculates the order total applying business rules.

**Rules:**

- **Taxes**: 16% on subtotal
- **Discounts**: 10% discount if subtotal > $1,000
- **Shipping**: Fixed cost of $50

**Response:**

- `Subtotal`: Subtotal without taxes
- `Taxes`: Calculated taxes
- `Discount`: Applied discount (if applicable)
- `Shipping`: Shipping cost
- `Total`: Final total

### 3. UpdateOrderStatus

Updates the order status.

**Valid states and transitions:**

- CREATED → PAID
- PAID → SHIPPED
- SHIPPED → DELIVERED

**Restrictions:**

- ❌ Skipping states is not allowed
- ❌ Cannot change an already delivered order (DELIVERED)
- ❌ If an invalid transition is attempted, a SOAP Fault is thrown

**Response:**

- `OrderId`: Order ID
- `PreviousStatus`: Previous status
- `NewStatus`: New status
- `Success`: Indicates if the operation was successful

### 4. GetOrderDetails

Gets all information about an order.

**Request:**

- `OrderId`: Order ID

**Response:**

- `Order`: Complete object with all order details

## Prerequisites

- .NET 8.0 SDK (for local development)
- MongoDB (local or remote instance)
- Docker (optional, for containerized deployment)

## Quick Start

### Local Development

1. **Copy configuration template**:
   ```bash
   cp appsettings.example.json appsettings.json
   ```

2. **Configure MongoDB connection** in `appsettings.json`:
   ```json
   {
     "MongoDB": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "OrderServiceDB"
     }
   }
   ```

3. **Run the service**:
   ```bash
   dotnet restore
   dotnet run
   ```

The service will be available at:

- **SOAP Endpoint**: `http://localhost:5000/OrderService.svc`
- **WSDL**: `http://localhost:5000/OrderService.svc?wsdl`
- **Health Check**: `http://localhost:5000/health`

### Docker Deployment

1. **Build the Docker image**:
   ```bash
   docker build -t soap-order-service:1.0.0 .
   ```

2. **Run the container**:
   ```bash
   docker run -d \
     -p 8080:80 \
     -e ASPNETCORE_ENVIRONMENT=Production \
     -e MongoDB__ConnectionString="mongodb://your-mongo-host:27017" \
     -e MongoDB__DatabaseName="OrderServiceDB" \
     --name soap-order-service \
     soap-order-service:1.0.0
   ```

3. **Access the service**:
   - **SOAP Endpoint**: `http://localhost:8080/OrderService.svc`
   - **WSDL**: `http://localhost:8080/OrderService.svc?wsdl`
   - **Health Check**: `http://localhost:8080/health`

### Docker Compose (Optional)

Create a `docker-compose.yml`:

```yaml
version: '3.8'
services:
  soap-order-service:
    build: .
    ports:
      - "8080:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - MongoDB__ConnectionString=mongodb://mongo:27017
      - MongoDB__DatabaseName=OrderServiceDB
    depends_on:
      - mongo
    restart: unless-stopped

  mongo:
    image: mongo:7
    ports:
      - "27017:27017"
    volumes:
      - mongo-data:/data/db
    restart: unless-stopped

volumes:
  mongo-data:
```

Run with:
```bash
docker-compose up -d
```

## Configuration

### Environment Variables

The service supports configuration via environment variables (recommended for production):

- `ASPNETCORE_ENVIRONMENT`: Set to `Production` for production deployments
- `MongoDB__ConnectionString`: MongoDB connection string
- `MongoDB__DatabaseName`: MongoDB database name

### Configuration Files

- `appsettings.json`: Base configuration (should not contain sensitive data in version control)
- `appsettings.Development.json`: Development-specific settings
- `appsettings.Production.json`: Production template (connection string should be set via environment variables)
- `appsettings.example.json`: Template file for reference

**Important:** Never commit `appsettings.json` with sensitive credentials. Use environment variables or secure configuration management in production.

### MongoDB Configuration

The service uses MongoDB for data persistence. Configure the connection:

**Via appsettings.json:**
```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "OrderServiceDB"
  }
}
```

**Via Environment Variables:**
```bash
export MongoDB__ConnectionString="mongodb://your-host:27017"
export MongoDB__DatabaseName="OrderServiceDB"
```

**Note:** Data is persisted in MongoDB. Orders will survive service restarts.

## Usage Example

### Create an Order

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
  <soap:Body>
    <CreateOrder xmlns="http://soaporderservice.com/">
      <request>
        <ClientId>123</ClientId>
        <Products>
          <ProductItem>
            <ProductId>1</ProductId>
            <Quantity>2</Quantity>
            <UnitPrice>100.00</UnitPrice>
          </ProductItem>
        </Products>
        <Address>
          <Street>Main Street 123</Street>
          <City>City</City>
          <State>State</State>
          <ZipCode>12345</ZipCode>
          <Country>USA</Country>
        </Address>
      </request>
    </CreateOrder>
  </soap:Body>
</soap:Envelope>
```

## Error Handling

The service uses SOAP Faults to handle errors:

- Order not found
- Invalid status transitions
- Incorrect data validations
- Attempts to modify delivered orders

## Business Rules Configuration

Configuration values (taxes, discounts, shipping) are defined as constants in `OrderService.cs`:

- `TAX_RATE`: 0.16 (16%)
- `DISCOUNT_THRESHOLD`: 1000 (discount threshold)
- `DISCOUNT_RATE`: 0.10 (10%)
- `SHIPPING_COST`: 50 (fixed cost)

## Deployment

### Production Checklist

- [ ] Set `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Configure MongoDB connection string via environment variables
- [ ] Ensure `IncludeExceptionDetailInFaults` is `false` (default in production)
- [ ] Configure proper logging levels
- [ ] Set up health check monitoring
- [ ] Configure reverse proxy (if needed) for HTTPS
- [ ] Set up MongoDB backups

### Health Checks

The service provides a health check endpoint at `/health` that validates MongoDB connectivity:

```bash
curl http://localhost:5000/health
```

Returns:
- `200 OK` if MongoDB connection is healthy
- `503 Service Unavailable` if MongoDB connection fails

### Versioning

The project follows [Semantic Versioning](https://semver.org/). See [CHANGELOG.md](CHANGELOG.md) for version history.

Current version: **1.0.0**

## Security Considerations

- Exception details are only included in SOAP faults during development
- Production deployments should use environment variables for sensitive configuration
- MongoDB connection strings should never be committed to version control
- Consider implementing authentication/authorization for production use
- Use HTTPS in production (configure reverse proxy)

## Testing

See [POSTMAN_GUIDE.md](POSTMAN_GUIDE.md) for detailed instructions on testing the service with Postman.
