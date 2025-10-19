# Docker Network Types - Complete Implementation Guide

This project demonstrates **all 6 Docker network drivers** using a real microservices architecture with Python Flask services and MongoDB.

## 🏗️ Architecture

### Microservices
1. **Gateway** (Port 5000) - API Gateway that exposes CRUD endpoints
2. **Product Micro** (Port 5001) - Product service with MongoDB connection
3. **MongoDB** (Port 27017) - Database for product storage

### Communication Flow
```
Client → Gateway (5000) → Product Micro (5001) → MongoDB (27017)
```

## 📁 Project Structure

```
microservices/
├── common/                          # Shared code for all examples
│   ├── gateway.py                   # Gateway microservice
│   ├── product_micro.py            # Product microservice
│   └── requirements.txt             # Python dependencies
│
├── 1-bridge-network/               # Bridge Network (Default)
│   ├── Dockerfile.gateway
│   ├── Dockerfile.product
│   ├── docker-compose.yml
│   └── README.md
│
├── 2-host-network/                 # Host Network
│   ├── Dockerfile.gateway
│   ├── Dockerfile.product
│   ├── docker-compose.yml
│   └── README.md
│
├── 3-none-network/                 # None Network (Isolated)
│   ├── Dockerfile.isolated
│   ├── docker-compose.yml
│   └── README.md
│
├── 4-overlay-network/              # Overlay Network (Swarm)
│   ├── Dockerfile.gateway
│   ├── Dockerfile.product
│   ├── docker-compose.yml
│   └── README.md
│
├── 5-macvlan-network/              # Macvlan Network (Linux only)
│   ├── Dockerfile.gateway
│   ├── Dockerfile.product
│   ├── setup.sh
│   └── README.md
│
└── 6-ipvlan-network/               # IPvlan Network (Linux only)
    ├── Dockerfile.gateway
    ├── Dockerfile.product
    ├── setup-l2.sh
    ├── setup-l3.sh
    └── README.md
```

## 🌐 Network Types Overview

| Network Type | Description | Platform Support | Use Case |
|--------------|-------------|------------------|----------|
| **Bridge** | Default isolated network on single host | ✅ All | Development, single-host apps |
| **Host** | Shares host network stack | ⚠️ Linux (limited on Win/Mac) | Max performance, specific ports |
| **None** | Completely isolated (no network) | ✅ All | Batch processing, security |
| **Overlay** | Multi-host networking for Swarm | ✅ All (requires Swarm) | Production clusters, scaling |
| **Macvlan** | Containers as physical devices | ❌ Linux only | Legacy apps, physical presence |
| **IPvlan** | Advanced IP addressing control | ❌ Linux only | VLAN tagging, complex routing |

## 🚀 Quick Start

### Prerequisites

```powershell
# Check Docker installation
docker --version
docker-compose --version

# For Overlay network
docker swarm init

# For Macvlan/IPvlan (Linux only)
# Requires Linux with kernel 4.2+
```

### 1️⃣ Bridge Network (Recommended First)

```powershell
cd microservices\1-bridge-network
docker-compose up -d

# Test
curl http://localhost:5000/health
curl -X POST http://localhost:5000/api/products `
  -H "Content-Type: application/json" `
  -d '{"name":"Laptop","price":999.99,"stock":10}'
curl http://localhost:5000/api/products

# Cleanup
docker-compose down
```

### 2️⃣ Host Network

```powershell
cd microservices\2-host-network
docker-compose up -d

# Test (same as bridge)
curl http://localhost:5000/health
curl http://localhost:5000/api/products

# Cleanup
docker-compose down
```

### 3️⃣ None Network (Isolated)

```powershell
cd microservices\3-none-network
docker-compose up -d

# View logs to see isolation
docker-compose logs -f

# Cleanup
docker-compose down
```

### 4️⃣ Overlay Network (Docker Swarm)

```powershell
# Initialize swarm first
docker swarm init

cd microservices\4-overlay-network

# Build images
docker build -f Dockerfile.gateway -t gateway:overlay ..
docker build -f Dockerfile.product -t product-micro:overlay ..

# Deploy stack
docker stack deploy -c docker-compose.yml productstack

# Test
curl http://localhost:5000/health
docker service ls

# Scale services
docker service scale productstack_gateway=3

# Cleanup
docker stack rm productstack
docker swarm leave --force
```

### 5️⃣ Macvlan Network (Linux Only)

```bash
cd microservices/5-macvlan-network

# Edit setup.sh with your network config
# PARENT_INTERFACE="eth0"
# SUBNET="192.168.1.0/24"
# GATEWAY="192.168.1.1"

chmod +x setup.sh
./setup.sh

# Test from another machine
curl http://192.168.1.132:5000/health

# Cleanup
docker stop gateway-macvlan product-micro-macvlan mongodb-macvlan
docker rm gateway-macvlan product-micro-macvlan mongodb-macvlan
docker network rm macvlan-network
```

### 6️⃣ IPvlan Network (Linux Only)

```bash
cd microservices/6-ipvlan-network

# L2 Mode (easier)
chmod +x setup-l2.sh
./setup-l2.sh

# OR L3 Mode (advanced)
chmod +x setup-l3.sh
./setup-l3.sh

# Test from another machine (L2 mode)
curl http://192.168.1.162:5000/health

# Cleanup
docker stop gateway-ipvlan product-micro-ipvlan mongodb-ipvlan
docker rm gateway-ipvlan product-micro-ipvlan mongodb-ipvlan
docker network rm ipvlan-l2-network
```

## 📊 Detailed Comparison

### When to Use Each Network Type

#### 🌉 Bridge Network
**✅ Use when:**
- Running containers on a single host
- Need isolation between different projects
- Standard development/testing scenarios
- Default choice for most applications

**❌ Avoid when:**
- Need multi-host communication (use overlay)
- Require maximum performance (use host)
- Need physical network presence (use macvlan)

**Example:** Microservices on a single development machine

---

#### 🏠 Host Network
**✅ Use when:**
- Need maximum network performance
- Must bind to specific host network interfaces
- Port mapping overhead is unacceptable
- Monitoring/diagnostic containers

**❌ Avoid when:**
- Port conflicts are likely
- Need network isolation
- Running on Windows/Mac (limited support)
- Multiple containers need same port

**Example:** High-performance web server, network monitoring tools

---

#### 🚫 None Network
**✅ Use when:**
- Batch processing with no network needs
- Security-sensitive operations (air-gapped)
- Processing files from volumes only
- Testing network isolation

**❌ Avoid when:**
- Need any network communication
- Running web services or APIs
- Containers need to talk to each other

**Example:** Data encryption, file processing, offline computations

---

#### ☁️ Overlay Network
**✅ Use when:**
- Multi-host deployments
- Docker Swarm orchestration
- Need service discovery across hosts
- Scaling across multiple machines
- Production container orchestration

**❌ Avoid when:**
- Single host is sufficient
- Not using Docker Swarm
- Setup complexity is not justified

**Example:** Production microservices cluster, distributed applications

---

#### 🔌 Macvlan Network
**✅ Use when:**
- Containers need physical network presence
- Legacy apps expect network devices
- Direct Layer 2 connectivity required
- Each container needs unique MAC address
- Migrating VMs to containers

**❌ Avoid when:**
- On Windows/Mac (not supported)
- In cloud environments
- Network has MAC address limits
- Don't need physical device simulation

**Example:** Network appliances, legacy database replication

---

#### 🎯 IPvlan Network
**✅ Use when:**
- Need IP control but not unique MACs
- Network has MAC address limits
- VLAN tagging required
- Complex routing scenarios (L3 mode)
- IPv6 deployments

**❌ Avoid when:**
- On Windows/Mac (not supported)
- Bridge network is sufficient
- Need unique MAC addresses
- Setup complexity not justified

**Example:** Multi-tenant environments, VLAN segmentation

---

## 🧪 Testing All Examples

### API Endpoints

All network examples (except none) expose the same endpoints:

```powershell
# Health check
GET /health

# Get all products
GET /api/products

# Get single product
GET /api/products/{id}

# Create product
POST /api/products
Content-Type: application/json
{
  "name": "Product Name",
  "price": 99.99,
  "description": "Description",
  "stock": 10
}

# Update product
PUT /api/products/{id}
Content-Type: application/json
{
  "price": 89.99,
  "stock": 15
}

# Delete product
DELETE /api/products/{id}
```

### Test Script (PowerShell)

```powershell
# Save as test-api.ps1

$BASE_URL = "http://localhost:5000"

# Health check
Write-Host "Testing health endpoint..."
$response = Invoke-RestMethod -Uri "$BASE_URL/health"
Write-Host "Health: $($response.status)"

# Create product
Write-Host "`nCreating product..."
$product = @{
    name = "Test Product"
    price = 99.99
    description = "Test Description"
    stock = 50
} | ConvertTo-Json

$created = Invoke-RestMethod -Uri "$BASE_URL/api/products" `
    -Method POST `
    -Body $product `
    -ContentType "application/json"

Write-Host "Created product ID: $($created._id)"

# Get all products
Write-Host "`nGetting all products..."
$products = Invoke-RestMethod -Uri "$BASE_URL/api/products"
Write-Host "Total products: $($products.Count)"

# Update product
Write-Host "`nUpdating product..."
$update = @{
    price = 79.99
    stock = 75
} | ConvertTo-Json

Invoke-RestMethod -Uri "$BASE_URL/api/products/$($created._id)" `
    -Method PUT `
    -Body $update `
    -ContentType "application/json"

Write-Host "Product updated"

# Delete product
Write-Host "`nDeleting product..."
Invoke-RestMethod -Uri "$BASE_URL/api/products/$($created._id)" `
    -Method DELETE

Write-Host "Product deleted"
Write-Host "`nAll tests completed!"
```

Run the test:
```powershell
.\test-api.ps1
```

## 🔍 Troubleshooting

### Port Already in Use

```powershell
# Find process using port
netstat -ano | findstr :5000

# Kill process (replace PID)
taskkill /PID <PID> /F
```

### Cannot Connect to Docker Daemon

```powershell
# Start Docker Desktop
# Or restart Docker service
Restart-Service docker
```

### Swarm Not Initialized (Overlay)

```powershell
docker swarm init
```

### Containers Not Communicating

```powershell
# Check network
docker network ls
docker network inspect <network-name>

# Check container logs
docker logs <container-name>

# Check container connectivity
docker exec <container-name> ping <other-container>
```

### MongoDB Connection Issues

```powershell
# Check MongoDB is running
docker ps | Select-String "mongo"

# Check MongoDB logs
docker logs <mongodb-container>

# Test MongoDB connection
docker exec <product-micro-container> ping mongodb
```

## 📚 Additional Resources

### Documentation
- [Docker Networking Overview](https://docs.docker.com/network/)
- [Docker Compose Networking](https://docs.docker.com/compose/networking/)
- [Docker Swarm Networking](https://docs.docker.com/network/overlay/)

### Related Topics
- Docker Volumes
- Docker Security
- Kubernetes Networking
- Service Mesh (Istio, Linkerd)

## 🎓 Learning Path

1. **Start with Bridge** - Understand basics
2. **Try Host** - Learn about performance vs isolation
3. **Experiment with None** - Understand complete isolation
4. **Explore Overlay** - Learn multi-host networking
5. **Study Macvlan** (Linux) - Physical network integration
6. **Master IPvlan** (Linux) - Advanced network control

## 💡 Best Practices

### General
- Use **bridge** for development
- Use **overlay** for production clusters
- Use **host** only when necessary
- Document network architecture
- Use Docker Compose for reproducibility

### Security
- Isolate sensitive workloads
- Use custom networks (not default bridge)
- Implement network policies
- Encrypt overlay networks
- Regular security audits

### Performance
- Host network for max performance
- Overlay with encryption has overhead
- Bridge is good balance
- Profile your specific use case

### Debugging
- Use `docker network inspect`
- Check container logs
- Test connectivity with ping/curl
- Monitor network traffic
- Use docker events for real-time monitoring

## 🤝 Contributing

Each network type folder contains:
- Dockerfiles for each service
- Configuration files (docker-compose.yml or shell scripts)
- Detailed README with examples
- Architecture diagrams

Feel free to:
- Add more examples
- Improve documentation
- Report issues
- Share your use cases

## 📝 License

This is an educational project demonstrating Docker networking concepts.

## ✅ Summary

You now have **6 complete examples** demonstrating all Docker network types:

1. ✅ **Bridge** - Default, single-host, isolated
2. ✅ **Host** - Maximum performance, shared host network
3. ✅ **None** - Complete isolation, no network
4. ✅ **Overlay** - Multi-host, Swarm orchestration
5. ✅ **Macvlan** - Physical network devices (Linux)
6. ✅ **IPvlan** - Advanced IP control (Linux)

Each example includes:
- Working microservices
- Complete documentation
- Setup instructions
- Test commands
- Troubleshooting guides

**Start with Bridge network and work your way through!**

---

**Happy Learning! 🐳🚀**
