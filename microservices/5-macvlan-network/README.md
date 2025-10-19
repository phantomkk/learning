# Macvlan Network Example

## Description
Macvlan network assigns a **MAC address** to each container, making it appear as a physical device on your network. Containers get IP addresses from your physical network and can be accessed directly by other devices on the same network.

## Features
- Containers appear as physical devices on the network
- Each container gets its own MAC address and IP from the physical network
- Direct Layer 2 connectivity
- No port mapping needed
- Low latency (direct network access)
- Useful for legacy applications expecting physical network presence

## Important Notes

### ⚠️ Platform Limitations
- **Windows/Mac**: Macvlan is **NOT supported** on Docker Desktop (Windows/Mac) because Docker runs in a VM
- **Linux Only**: Requires native Linux with Docker Engine
- Requires promiscuous mode on the network interface
- May not work in cloud environments or with certain network configurations

### Network Requirements
- Physical network interface (e.g., eth0, ens33)
- Subnet information for your local network
- Available IP range that doesn't conflict with DHCP
- Network switch that allows promiscuous mode

## How to Run (Linux Only)

### Step 1: Identify Your Network Configuration

```bash
# Find your network interface
ip addr
# Look for: eth0, ens33, enp0s3, etc.

# Find your network details
ip route
# Note the default gateway and subnet
```

### Step 2: Update Configuration

Edit `setup.sh` and update these values:

```bash
PARENT_INTERFACE="eth0"        # Your interface from Step 1
SUBNET="192.168.1.0/24"        # Your network subnet
GATEWAY="192.168.1.1"          # Your gateway
IP_RANGE="192.168.1.128/25"   # Available IP range for containers
```

### Step 3: Run Setup Script

```bash
# Navigate to the macvlan network folder
cd microservices/5-macvlan-network

# Make script executable
chmod +x setup.sh

# Run the setup script
./setup.sh
```

### Alternative: Manual Setup

```bash
# Create macvlan network
docker network create -d macvlan \
  --subnet=192.168.1.0/24 \
  --gateway=192.168.1.1 \
  --ip-range=192.168.1.128/25 \
  -o parent=eth0 \
  macvlan-network

# Build images
docker build -f Dockerfile.gateway -t gateway:macvlan ..
docker build -f Dockerfile.product -t product-micro:macvlan ..

# Run containers with specific IPs
docker run -d --name mongodb-macvlan \
  --network macvlan-network --ip 192.168.1.130 \
  mongo:7.0

docker run -d --name product-micro-macvlan \
  --network macvlan-network --ip 192.168.1.131 \
  -e MONGO_HOST=192.168.1.130 \
  product-micro:macvlan

docker run -d --name gateway-macvlan \
  --network macvlan-network --ip 192.168.1.132 \
  -e PRODUCT_MICRO_HOST=192.168.1.131 \
  gateway:macvlan
```

## Test the Services

### From Another Machine on the Same Network

```bash
# Check Gateway health
curl http://192.168.1.132:5000/health

# Create a product
curl -X POST http://192.168.1.132:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Network Device","price":399.99,"description":"Physical network presence","stock":25}'

# Get all products
curl http://192.168.1.132:5000/api/products

# Ping containers as if they were physical devices
ping 192.168.1.132
ping 192.168.1.131
ping 192.168.1.130
```

### From Host Machine (Requires Special Bridge)

```bash
# Host typically cannot reach macvlan containers directly
# You need to create a macvlan bridge on the host

# Create macvlan interface on host
sudo ip link add macvlan-shim link eth0 type macvlan mode bridge
sudo ip addr add 192.168.1.200/32 dev macvlan-shim
sudo ip link set macvlan-shim up
sudo ip route add 192.168.1.128/25 dev macvlan-shim

# Now you can access from host
curl http://192.168.1.132:5000/health
```

## Inspect Network

```bash
# List networks
docker network ls

# Inspect macvlan network
docker network inspect macvlan-network

# Check container network settings
docker inspect gateway-macvlan | grep -A 10 "Networks"

# Verify MAC addresses
docker exec gateway-macvlan ip addr
```

## Clean Up

```bash
# Stop and remove containers
docker stop gateway-macvlan product-micro-macvlan mongodb-macvlan
docker rm gateway-macvlan product-micro-macvlan mongodb-macvlan

# Remove network
docker network rm macvlan-network

# Remove host macvlan interface (if created)
sudo ip link delete macvlan-shim
```

## Architecture

```
Physical Network (192.168.1.0/24)
├── Router/Gateway (192.168.1.1)
├── Your Computer (192.168.1.10)
├── Other Devices (192.168.1.11-127)
│
└── Docker Macvlan Network (192.168.1.128-255)
    ├── MongoDB Container
    │   ├── IP: 192.168.1.130
    │   └── MAC: 02:42:c0:a8:01:82
    │
    ├── Product Micro Container
    │   ├── IP: 192.168.1.131
    │   └── MAC: 02:42:c0:a8:01:83
    │
    └── Gateway Container
        ├── IP: 192.168.1.132
        └── MAC: 02:42:c0:a8:01:84

All containers appear as physical devices on the network
```

## Use Cases

### ✅ Good Use Cases:
- Legacy applications expecting physical network presence
- Applications requiring direct network access without NAT
- Network monitoring/security tools
- Applications that need to bind to specific MAC addresses
- Migrating physical machines to containers
- High-performance networking with minimal overhead

### ❌ Bad Use Cases:
- Cloud environments (most don't support promiscuous mode)
- Windows/Mac development (not supported)
- Environments where you can't control network configuration
- When security isolation is a priority
- Dynamic/portable deployments

## Troubleshooting

### Issue: Cannot reach containers from host

**Solution**: Create a macvlan shim interface on the host (see "From Host Machine" section above)

### Issue: Containers can't connect to each other

**Solution**: Ensure your network switch supports promiscuous mode or VEPA mode

### Issue: No network connectivity

**Solution**: 
- Check if promiscuous mode is enabled: `ip link show eth0`
- Enable it: `sudo ip link set eth0 promisc on`
- Verify parent interface is correct

### Issue: IP conflicts

**Solution**: Ensure IP range doesn't overlap with DHCP range. Reserve IP range in your router.

## Security Considerations

- Containers are directly accessible from the physical network
- No built-in network isolation between containers and other network devices
- Firewall rules should be configured carefully
- Consider using VLAN tagging for additional security
