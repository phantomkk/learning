#!/usr/bin/env bash

# IPvlan Network Setup Script for Linux (L3 Mode)
# L3 mode provides routing between containers and external networks

# IMPORTANT: Update these values
PARENT_INTERFACE="eth0"           # Your physical network interface
CONTAINER_SUBNET="192.168.100.0/24"  # Separate subnet for containers (Layer 3)
GATEWAY_IP="192.168.100.1"        # Gateway for container subnet

echo "=== IPvlan L3 Mode Setup ==="
echo ""

# Create ipvlan network in L3 mode
echo "Creating ipvlan network (L3 mode)..."
docker network create -d ipvlan \
  --subnet=$CONTAINER_SUBNET \
  --ip-range=192.168.100.128/25 \
  -o parent=$PARENT_INTERFACE \
  -o ipvlan_mode=l3 \
  ipvlan-l3-network

# Build images
echo "Building images..."
docker build -f Dockerfile.gateway -t gateway:ipvlan ..
docker build -f Dockerfile.product -t product-micro:ipvlan ..

# Run MongoDB
echo "Starting MongoDB..."
docker run -d \
  --name mongodb-ipvlan-l3 \
  --network ipvlan-l3-network \
  --ip 192.168.100.130 \
  -v mongo-data-ipvlan-l3:/data/db \
  mongo:7.0

sleep 5

# Run Product Micro
echo "Starting Product Micro..."
docker run -d \
  --name product-micro-ipvlan-l3 \
  --network ipvlan-l3-network \
  --ip 192.168.100.131 \
  -e MONGO_HOST=192.168.100.130 \
  -e MONGO_PORT=27017 \
  product-micro:ipvlan

sleep 3

# Run Gateway
echo "Starting Gateway..."
docker run -d \
  --name gateway-ipvlan-l3 \
  --network ipvlan-l3-network \
  --ip 192.168.100.132 \
  -e PRODUCT_MICRO_HOST=192.168.100.131 \
  -e PRODUCT_MICRO_PORT=5001 \
  gateway:ipvlan

echo ""
echo "IPvlan L3 network setup complete!"
echo "Containers are on separate subnet: 192.168.100.0/24"
echo ""
echo "Note: You may need to configure routing on your network"
echo "to access containers from external machines."
echo ""
echo "Container IPs:"
echo "  - Gateway: 192.168.100.132:5000"
echo "  - Product Micro: 192.168.100.131:5001"
echo "  - MongoDB: 192.168.100.130:27017"
