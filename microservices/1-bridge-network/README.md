# Bridge Network Example

## Description
Bridge is the **default** Docker network driver. It creates a private internal network on the Docker host where containers can communicate with each other using container names as hostnames.

## Features
- Containers on the same bridge network can communicate
- Provides isolation from other bridge networks
- DNS-based service discovery (container name resolution)
- Port mapping to host machine

## How to Run

```powershell
# Navigate to the bridge network folder
cd microservices\1-bridge-network

# Start all services
docker-compose up -d

# Check container status
docker-compose ps

# View logs
docker-compose logs -f

# Stop all services
docker-compose down
```

## Test the Services

```powershell
# Check Gateway health
curl http://localhost:5000/health

# Create a product
curl -X POST http://localhost:5000/api/products `
  -H "Content-Type: application/json" `
  -d '{"name":"Laptop","price":999.99,"description":"Gaming laptop","stock":10}'

# Get all products
curl http://localhost:5000/api/products

# Get single product (replace <id> with actual product ID)
curl http://localhost:5000/api/products/<id>

# Update a product
curl -X PUT http://localhost:5000/api/products/<id> `
  -H "Content-Type: application/json" `
  -d '{"price":899.99,"stock":15}'

# Delete a product
curl -X DELETE http://localhost:5000/api/products/<id>
```

## Network Details

```powershell
# Inspect the bridge network
docker network inspect 1-bridge-network_bridge-network

# Check container connectivity
docker exec gateway-bridge ping -c 3 product-micro
docker exec product-micro-bridge ping -c 3 mongodb
```

## Architecture
```
Host Machine (localhost)
    ↓ Port 5000
[Gateway Container] ←→ [Product Micro Container] ←→ [MongoDB Container]
         ↑                      ↑                           ↑
    Container Name         Container Name              Container Name
    (gateway)              (product-micro)             (mongodb)
         └──────────────────────┴───────────────────────────┘
                    Bridge Network (bridge-network)
```
