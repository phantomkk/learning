# API Testing Script for Docker Network Examples
# Usage: .\test-api.ps1 -BaseUrl "http://localhost:5000"

param(
    [string]$BaseUrl = "http://localhost:5000"
)

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "  Docker Network API Testing Script  " -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Testing API at: $BaseUrl" -ForegroundColor Yellow
Write-Host ""

# Test 1: Health Check
Write-Host "[1/6] Testing Health Endpoint..." -ForegroundColor Green
try {
    $health = Invoke-RestMethod -Uri "$BaseUrl/health" -Method GET
    Write-Host "✓ Health Status: $($health.status)" -ForegroundColor Green
    Write-Host "  Service: $($health.service)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Health check failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Test 2: Get All Products (should be empty initially)
Write-Host "`n[2/6] Getting All Products..." -ForegroundColor Green
try {
    $products = Invoke-RestMethod -Uri "$BaseUrl/api/products" -Method GET
    Write-Host "✓ Retrieved $($products.Count) products" -ForegroundColor Green
} catch {
    Write-Host "✗ Failed to get products: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Test 3: Create Product
Write-Host "`n[3/6] Creating New Product..." -ForegroundColor Green
$newProduct = @{
    name = "Test Laptop"
    price = 1299.99
    description = "High-performance gaming laptop"
    stock = 15
} | ConvertTo-Json

try {
    $created = Invoke-RestMethod -Uri "$BaseUrl/api/products" `
        -Method POST `
        -Body $newProduct `
        -ContentType "application/json"
    
    $productId = $created._id
    Write-Host "✓ Product created successfully!" -ForegroundColor Green
    Write-Host "  ID: $productId" -ForegroundColor Gray
    Write-Host "  Name: $($created.name)" -ForegroundColor Gray
    Write-Host "  Price: `$$($created.price)" -ForegroundColor Gray
    Write-Host "  Stock: $($created.stock)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to create product: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Test 4: Get Single Product
Write-Host "`n[4/6] Getting Single Product..." -ForegroundColor Green
try {
    $product = Invoke-RestMethod -Uri "$BaseUrl/api/products/$productId" -Method GET
    Write-Host "✓ Product retrieved successfully!" -ForegroundColor Green
    Write-Host "  Name: $($product.name)" -ForegroundColor Gray
    Write-Host "  Price: `$$($product.price)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to get product: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Test 5: Update Product
Write-Host "`n[5/6] Updating Product..." -ForegroundColor Green
$updateData = @{
    price = 1199.99
    stock = 20
    description = "Updated: High-performance gaming laptop with discount"
} | ConvertTo-Json

try {
    $updated = Invoke-RestMethod -Uri "$BaseUrl/api/products/$productId" `
        -Method PUT `
        -Body $updateData `
        -ContentType "application/json"
    
    Write-Host "✓ Product updated successfully!" -ForegroundColor Green
    Write-Host "  New Price: `$$($updated.price)" -ForegroundColor Gray
    Write-Host "  New Stock: $($updated.stock)" -ForegroundColor Gray
    Write-Host "  New Description: $($updated.description)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to update product: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Test 6: Delete Product
Write-Host "`n[6/6] Deleting Product..." -ForegroundColor Green
try {
    $deleted = Invoke-RestMethod -Uri "$BaseUrl/api/products/$productId" -Method DELETE
    Write-Host "✓ Product deleted successfully!" -ForegroundColor Green
    Write-Host "  Message: $($deleted.message)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Failed to delete product: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
Start-Sleep -Seconds 1

# Verify deletion
Write-Host "`n[Verification] Checking Product is Deleted..." -ForegroundColor Green
try {
    $product = Invoke-RestMethod -Uri "$BaseUrl/api/products/$productId" -Method GET -ErrorAction Stop
    Write-Host "✗ Product still exists (should have been deleted)" -ForegroundColor Red
} catch {
    if ($_.Exception.Response.StatusCode.value__ -eq 404) {
        Write-Host "✓ Product successfully deleted (404 Not Found)" -ForegroundColor Green
    } else {
        Write-Host "? Unexpected error: $($_.Exception.Message)" -ForegroundColor Yellow
    }
}

# Final Summary
Write-Host "`n======================================" -ForegroundColor Cyan
Write-Host "  All Tests Completed Successfully!  " -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Test Summary:" -ForegroundColor Yellow
Write-Host "  ✓ Health check" -ForegroundColor Green
Write-Host "  ✓ List products" -ForegroundColor Green
Write-Host "  ✓ Create product" -ForegroundColor Green
Write-Host "  ✓ Get single product" -ForegroundColor Green
Write-Host "  ✓ Update product" -ForegroundColor Green
Write-Host "  ✓ Delete product" -ForegroundColor Green
Write-Host ""
Write-Host "The API is working correctly! 🎉" -ForegroundColor Green
