# Guide to Test the SOAP Service with Postman

## Base Configuration

### Service URL

```
http://localhost:5000/OrderService.svc
```

### Required Headers

```
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://soaporderservice.com/IOrderService/CreateOrder"
```

**Note:** The `SOAPAction` value changes according to the operation you want to call.

---

## 1. CreateOrder

### Headers

```
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://soaporderservice.com/IOrderService/CreateOrder"
```

### Body (raw XML)

**Recommended format (with request element):**

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:CreateOrder>
         <tns:request>
            <contracts:ClientId>123</contracts:ClientId>
            <contracts:Products>
               <models:ProductItem>
                  <models:ProductId>1</models:ProductId>
                  <models:Quantity>2</models:Quantity>
                  <models:UnitPrice>150.00</models:UnitPrice>
               </models:ProductItem>
               <models:ProductItem>
                  <models:ProductId>2</models:ProductId>
                  <models:Quantity>1</models:Quantity>
                  <models:UnitPrice>500.00</models:UnitPrice>
               </models:ProductItem>
            </contracts:Products>
            <contracts:Address>
               <models:Street>Main Street 123</models:Street>
               <models:City>New York</models:City>
               <models:State>NY</models:State>
               <models:ZipCode>10001</models:ZipCode>
               <models:Country>USA</models:Country>
            </contracts:Address>
         </tns:request>
      </tns:CreateOrder>
   </soap:Body>
</soap:Envelope>
```

### Expected Response

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CreateOrderResponse xmlns="http://soaporderservice.com/">
         <OrderId xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">1</OrderId>
         <Status xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">CREATED</Status>
         <CreatedDate xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">2024-01-15T10:30:00Z</CreatedDate>
      </CreateOrderResponse>
   </s:Body>
</s:Envelope>
```

---

## 2. CalculateOrderTotal

**Note:** First you must create an order to get a valid OrderId.

### Headers

```
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://soaporderservice.com/IOrderService/CalculateOrderTotal"
```

### Body (raw XML)

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">
   <soap:Header/>
   <soap:Body>
      <tns:CalculateOrderTotal>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
         </tns:request>
      </tns:CalculateOrderTotal>
   </soap:Body>
</soap:Envelope>
```

### Expected Response

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <CalculateOrderTotalResponse xmlns="http://soaporderservice.com/">
         <Subtotal xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">800.00</Subtotal>
         <Taxes xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">128.00</Taxes>
         <Discount xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">0.00</Discount>
         <Shipping xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">50.00</Shipping>
         <Total xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">978.00</Total>
      </CalculateOrderTotalResponse>
   </s:Body>
</s:Envelope>
```

**Note:** If the subtotal is greater than $1,000, you will see a 10% discount.

---

## 3. UpdateOrderStatus

### Headers

```
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://soaporderservice.com/IOrderService/UpdateOrderStatus"
```

### Body (raw XML) - Change to PAID

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:UpdateOrderStatus>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
            <contracts:NewStatus>PAID</contracts:NewStatus>
         </tns:request>
      </tns:UpdateOrderStatus>
   </soap:Body>
</soap:Envelope>
```

### Body (raw XML) - Change to SHIPPED

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:UpdateOrderStatus>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
            <contracts:NewStatus>SHIPPED</contracts:NewStatus>
         </tns:request>
      </tns:UpdateOrderStatus>
   </soap:Body>
</soap:Envelope>
```

### Body (raw XML) - Change to DELIVERED

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:UpdateOrderStatus>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
            <contracts:NewStatus>DELIVERED</contracts:NewStatus>
         </tns:request>
      </tns:UpdateOrderStatus>
   </soap:Body>
</soap:Envelope>
```

### Expected Response

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <UpdateOrderStatusResponse xmlns="http://soaporderservice.com/">
         <OrderId xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">1</OrderId>
         <PreviousStatus xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">CREATED</PreviousStatus>
         <NewStatus xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">PAID</NewStatus>
         <Success xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">true</Success>
      </UpdateOrderStatusResponse>
   </s:Body>
</s:Envelope>
```

---

## 4. GetOrderDetails

### Headers

```
Content-Type: text/xml; charset=utf-8
SOAPAction: "http://soaporderservice.com/IOrderService/GetOrderDetails"
```

### Body (raw XML)

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">
   <soap:Header/>
   <soap:Body>
      <tns:GetOrderDetails>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
         </tns:request>
      </tns:GetOrderDetails>
   </soap:Body>
</soap:Envelope>
```

### Expected Response

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <GetOrderDetailsResponse xmlns="http://soaporderservice.com/">
         <Order xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts">
            <OrderId xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">1</OrderId>
            <ClientId xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">123</ClientId>
            <Products xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
               <ProductItem>
                  <ProductId>1</ProductId>
                  <Quantity>2</Quantity>
                  <UnitPrice>150.00</UnitPrice>
               </ProductItem>
            </Products>
            <Address xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
               <Street>Main Street 123</Street>
               <City>New York</City>
               <State>NY</State>
               <ZipCode>10001</ZipCode>
               <Country>USA</Country>
            </Address>
            <Status xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">PAID</Status>
            <CreatedDate xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">2024-01-15T10:30:00Z</CreatedDate>
            <Subtotal xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">800.00</Subtotal>
            <Taxes xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">128.00</Taxes>
            <Discount xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">0.00</Discount>
            <Shipping xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">50.00</Shipping>
            <Total xmlns="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">978.00</Total>
         </Order>
      </GetOrderDetailsResponse>
   </s:Body>
</s:Envelope>
```

---

## Steps in Postman

1. **Create a new Request**

   - Method: `POST`
   - URL: `http://localhost:5000/OrderService.svc`

2. **Configure Headers**

   - Add `Content-Type: text/xml; charset=utf-8`
   - Add `SOAPAction` with the value corresponding to the operation

3. **Configure Body**

   - Select `raw`
   - Select `XML` from the dropdown
   - Paste the XML corresponding to the operation

4. **Send Request**
   - Click `Send`
   - Review the response

---

## Error Testing (SOAP Faults)

### Try to update a non-existent order

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:UpdateOrderStatus>
         <tns:request>
            <contracts:OrderId>999</contracts:OrderId>
            <contracts:NewStatus>PAID</contracts:NewStatus>
         </tns:request>
      </tns:UpdateOrderStatus>
   </soap:Body>
</soap:Envelope>
```

### Try to skip a state (e.g., CREATED → SHIPPED)

```xml
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/" 
               xmlns:tns="http://soaporderservice.com/"
               xmlns:contracts="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Contracts"
               xmlns:models="http://schemas.datacontract.org/2004/07/SOAP_Order_Service.Models">
   <soap:Header/>
   <soap:Body>
      <tns:UpdateOrderStatus>
         <tns:request>
            <contracts:OrderId>1</contracts:OrderId>
            <contracts:NewStatus>SHIPPED</contracts:NewStatus>
         </tns:request>
      </tns:UpdateOrderStatus>
   </soap:Body>
</soap:Envelope>
```

**Expected response (SOAP Fault):**

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
   <s:Body>
      <s:Fault>
         <faultcode>s:Client</faultcode>
         <faultstring>Invalid status transition: CREATED → SHIPPED...</faultstring>
      </s:Fault>
   </s:Body>
</s:Envelope>
```

---

## Get the WSDL

To view the service definition, open in your browser:

```
http://localhost:5000/OrderService.svc?wsdl
```

This will show you the complete SOAP service contract.
