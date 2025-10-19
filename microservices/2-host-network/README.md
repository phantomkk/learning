# Host Network Example

## Description
Host network mode **removes network isolation** between the container and the Docker host. Containers share the host's network stack directly, providing maximum network performance but at the cost of isolation.

## Features
- Direct access to host network interfaces
- No port mapping needed (containers use host ports directly)
- Maximum network performance (no NAT overhead)
- Less isolation (security consideration)
- Only works on Linux hosts (limited support on Windows/Mac Docker Desktop)

## Important Notes
⚠️ **Windows/Mac Limitation**: Host networking is primarily designed for Linux. On Windows and Mac, Docker Desktop runs in a VM, so `network_mode: host` connects to the VM's network, not your actual host machine.

For demonstration purposes, this example uses different ports:
- MongoDB: 27018 (instead of 27017)
- Product Micro: 5001
- Gateway: 5000

## How to Run

```powershell
# Navigate to the host network folder
cd microservices\2-host-network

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
  -d '{"name":"Desktop PC","price":1299.99,"description":"Workstation","stock":5}'

# Get all products
curl http://localhost:5000/api/products
```

## Network Details

```powershell
# List containers (note they all use host network)
docker ps

# Check network mode
docker inspect gateway-host | Select-String "NetworkMode"
docker inspect product-micro-host | Select-String "NetworkMode"

# All containers share the host's network namespace
# They communicate via localhost
```

## Architecture
```
Host Machine Network Stack (Shared)
    ↓
[Gateway Container] → localhost:5001 → [Product Micro Container] → localhost:27018 → [MongoDB Container]
         ↓                                      ↓                                          ↓
    Port 5000                              Port 5001                                  Port 27018
         └───────────────────────────────────────┴────────────────────────────────────────┘
                          All on Host Network (no isolation)
```

## Use Cases
- Maximum network performance required
- Need to bind to specific host interfaces
- Legacy applications requiring host network access
- Monitoring/diagnostic containers
