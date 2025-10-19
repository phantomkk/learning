# IPvlan Network Example

## Description
IPvlan gives you **complete control** over IPv4 and IPv6 addressing. Unlike macvlan (which assigns unique MAC addresses), ipvlan uses the **same MAC address** as the parent interface but different IP addresses. It supports both Layer 2 (L2) and Layer 3 (L3) modes.

## Features
- All containers share the same MAC address as parent interface
- Full control over IP addressing (IPv4 and IPv6)
- More efficient than macvlan (fewer MAC addresses)
- Supports VLAN tagging and advanced routing
- Two modes: L2 (Layer 2 switching) and L3 (Layer 3 routing)
- Better performance in some scenarios compared to macvlan

## IPvlan Modes

### L2 Mode (Layer 2)
- Containers on the same Layer 2 network as parent interface
- Similar to macvlan but uses same MAC address
- Containers get IPs from the physical network
- Requires external router for inter-subnet communication

### L3 Mode (Layer 3)
- Containers on a separate subnet
- Docker handles routing between container and external networks
- More isolation and flexibility
- Better for complex network topologies

## Important Notes

### ⚠️ Platform Limitations
- **Windows/Mac**: IPvlan is **NOT supported** on Docker Desktop (requires Linux kernel 4.2+)
- **Linux Only**: Requires native Linux with Docker Engine
- Requires kernel support (check with `uname -r` - need 4.2+)
- May not work in all cloud environments

## How to Run (Linux Only)

### Option 1: L2 Mode (Recommended for Beginners)

#### Step 1: Identify Your Network Configuration

```bash
# Find your network interface
ip addr
# Look for: eth0, ens33, enp0s3, etc.

# Find your network details
ip route
# Note the default gateway and subnet
```

#### Step 2: Update Configuration

Edit `setup-l2.sh` and update these values:

```bash
PARENT_INTERFACE="eth0"        # Your interface
SUBNET="192.168.1.0/24"        # Your network subnet
GATEWAY="192.168.1.1"          # Your gateway
IP_RANGE="192.168.1.160/27"   # Available IP range
```

#### Step 3: Run Setup Script

```bash
# Navigate to the ipvlan network folder
cd microservices/6-ipvlan-network

# Make script executable
chmod +x setup-l2.sh

# Run the setup script
./setup-l2.sh
```

### Option 2: L3 Mode (Advanced)

```bash
# Make script executable
chmod +x setup-l3.sh

# Edit setup-l3.sh if needed (uses separate subnet)
# Run the setup script
./setup-l3.sh
```

### Manual L2 Setup

```bash
# Create ipvlan L2 network
docker network create -d ipvlan \
  --subnet=192.168.1.0/24 \
  --gateway=192.168.1.1 \
  --ip-range=192.168.1.160/27 \
  -o parent=eth0 \
  -o ipvlan_mode=l2 \
  ipvlan-l2-network

# Build and run containers
docker build -f Dockerfile.gateway -t gateway:ipvlan ..
docker build -f Dockerfile.product -t product-micro:ipvlan ..

docker run -d --name mongodb-ipvlan \
  --network ipvlan-l2-network --ip 192.168.1.160 \
  mongo:7.0

docker run -d --name product-micro-ipvlan \
  --network ipvlan-l2-network --ip 192.168.1.161 \
  -e MONGO_HOST=192.168.1.160 \
  product-micro:ipvlan

docker run -d --name gateway-ipvlan \
  --network ipvlan-l2-network --ip 192.168.1.162 \
  -e PRODUCT_MICRO_HOST=192.168.1.161 \
  gateway:ipvlan
```

### Manual L3 Setup

```bash
# Create ipvlan L3 network
docker network create -d ipvlan \
  --subnet=192.168.100.0/24 \
  --ip-range=192.168.100.128/25 \
  -o parent=eth0 \
  -o ipvlan_mode=l3 \
  ipvlan-l3-network

# Run containers (similar to L2 but with different IPs)
```

## Test the Services

### For L2 Mode (From Another Machine)

```bash
# Check Gateway health
curl http://192.168.1.162:5000/health

# Create a product
curl -X POST http://192.168.1.162:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"IPvlan Device","price":599.99,"description":"Layer 2 networking","stock":30}'

# Get all products
curl http://192.168.1.162:5000/api/products

# Ping containers
ping 192.168.1.162
```

### For L3 Mode

```bash
# L3 mode requires routing configuration
# Test from host or configure routes on your router

# From host (if routing is configured)
curl http://192.168.100.132:5000/health
```

## Inspect Network

```bash
# List networks
docker network ls | grep ipvlan

# Inspect ipvlan network
docker network inspect ipvlan-l2-network

# Check container network settings
docker exec gateway-ipvlan ip addr

# Verify all containers share the same MAC but different IPs
docker exec gateway-ipvlan ip link
docker exec product-micro-ipvlan ip link
# Notice: Same MAC address as parent interface!
```

## Clean Up

```bash
# For L2 Mode
docker stop gateway-ipvlan product-micro-ipvlan mongodb-ipvlan
docker rm gateway-ipvlan product-micro-ipvlan mongodb-ipvlan
docker network rm ipvlan-l2-network

# For L3 Mode
docker stop gateway-ipvlan-l3 product-micro-ipvlan-l3 mongodb-ipvlan-l3
docker rm gateway-ipvlan-l3 product-micro-ipvlan-l3 mongodb-ipvlan-l3
docker network rm ipvlan-l3-network
```

## Architecture

### L2 Mode
```
Physical Network (192.168.1.0/24)
    ↓
Parent Interface (eth0)
MAC: aa:bb:cc:dd:ee:ff
    ↓
┌───────────────────────────────────────────────┐
│ IPvlan L2 Network                             │
│ All containers share MAC: aa:bb:cc:dd:ee:ff   │
├───────────────────────────────────────────────┤
│ MongoDB Container                             │
│ IP: 192.168.1.160                            │
│ MAC: aa:bb:cc:dd:ee:ff (shared)              │
├───────────────────────────────────────────────┤
│ Product Micro Container                       │
│ IP: 192.168.1.161                            │
│ MAC: aa:bb:cc:dd:ee:ff (shared)              │
├───────────────────────────────────────────────┤
│ Gateway Container                             │
│ IP: 192.168.1.162                            │
│ MAC: aa:bb:cc:dd:ee:ff (shared)              │
└───────────────────────────────────────────────┘
```

### L3 Mode
```
Physical Network (192.168.1.0/24)
    ↓
Parent Interface (eth0)
    ↓
Layer 3 Routing (Docker)
    ↓
Container Subnet (192.168.100.0/24)
    ↓
┌───────────────────────────────────┐
│ IPvlan L3 Network                 │
├───────────────────────────────────┤
│ MongoDB: 192.168.100.130          │
│ Product Micro: 192.168.100.131    │
│ Gateway: 192.168.100.132          │
└───────────────────────────────────┘
```

## Comparison: IPvlan vs Macvlan

| Feature | IPvlan | Macvlan |
|---------|--------|---------|
| MAC addresses | Same as parent (shared) | Unique per container |
| Performance | Slightly better | Very good |
| Switch compatibility | Better (no MAC limit concerns) | May hit MAC limit |
| IEEE 802.1q VLAN | Supported | Supported |
| Modes | L2 and L3 | Bridge, VEPA, Private, Passthrough |
| Complexity | More complex | Simpler |

## Use Cases

### ✅ Good Use Cases:
- When you need direct network access but want to avoid MAC proliferation
- Networks with MAC address limits
- Complex routing scenarios (L3 mode)
- IPv6 deployments
- VLAN tagging and segmentation
- Container density where MAC limit is a concern
- Advanced network topologies

### ❌ Bad Use Cases:
- Windows/Mac development (not supported)
- Cloud environments without kernel support
- Simple deployments (bridge network is easier)
- When you need unique MAC addresses per container

## Troubleshooting

### Issue: Network not working

**Solution**: 
```bash
# Check kernel version (need 4.2+)
uname -r

# Verify ipvlan module
lsmod | grep ipvlan
modprobe ipvlan
```

### Issue: L3 mode - can't reach containers from external network

**Solution**: Configure routing on your network router to route container subnet through the Docker host

```bash
# Add route on external machines
sudo ip route add 192.168.100.0/24 via <docker-host-ip>
```

### Issue: Containers can't communicate

**Solution**: 
- L2 mode: Check gateway and subnet configuration
- L3 mode: Verify routing is working
- Check firewall rules: `iptables -L`

### Issue: Permission denied

**Solution**: IPvlan requires NET_ADMIN capability
```bash
# Run with privileges if needed
docker run --cap-add=NET_ADMIN ...
```

## Advanced Configuration

### VLAN Tagging (L2 Mode)

```bash
# Create IPvlan with VLAN 100
docker network create -d ipvlan \
  --subnet=192.168.100.0/24 \
  -o parent=eth0.100 \
  -o ipvlan_mode=l2 \
  ipvlan-vlan100
```

### IPv6 Support

```bash
# Create dual-stack IPvlan network
docker network create -d ipvlan \
  --subnet=192.168.1.0/24 \
  --ipv6 --subnet=2001:db8:1::/64 \
  -o parent=eth0 \
  ipvlan-ipv6
```

## Security Considerations

- Containers share MAC address (less isolation than macvlan)
- L2 mode: Containers on same network as physical devices
- L3 mode: Better isolation with separate subnet
- Configure firewall rules appropriately
- Consider using network policies for additional security
