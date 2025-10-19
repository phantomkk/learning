#!/usr/bin/env bash

# IPvlan Network Setup Script for Linux (L2 Mode)
# This script creates an ipvlan network and runs containers

# IMPORTANT: Update these values for your network
PARENT_INTERFACE="eth0"        # Your physical network interface (use: ip addr)
SUBNET="192.168.1.0/24"        # Your network subnet
GATEWAY="192.168.1.1"          # Your network gateway
IP_RANGE="192.168.1.160/27"   # IP range for containers (non-overlapping with DHCP)

echo "=== IPvlan L2 Mode Setup ==="
echo ""

# Create ipvlan network in L2 mode
echo "Creating ipvlan network (L2 mode)..."
docker network create -d ipvlan \
  --subnet=$SUBNET \
  --gateway=$GATEWAY \
  --ip-range=$IP_RANGE \
  -o parent=$PARENT_INTERFACE \
  -o ipvlan_mode=l2 \
  ipvlan-l2-network

# Build images
echo "Building images..."
docker build -f Dockerfile.gateway -t gateway:ipvlan ..
docker build -f Dockerfile.product -t product-micro:ipvlan ..

# Run MongoDB
echo "Starting MongoDB..."
docker run -d \
  --name mongodb-ipvlan \
  --network ipvlan-l2-network \
  --ip 192.168.1.160 \
  -v mongo-data-ipvlan:/data/db \
  mongo:7.0

sleep 5

# Run Product Micro
echo "Starting Product Micro..."
docker run -d \
  --name product-micro-ipvlan \
  --network ipvlan-l2-network \
  --ip 192.168.1.161 \
  -e MONGO_HOST=192.168.1.160 \
  -e MONGO_PORT=27017 \
  product-micro:ipvlan

sleep 3

# Run Gateway
echo "Starting Gateway..."
docker run -d \
  --name gateway-ipvlan \
  --network ipvlan-l2-network \
  --ip 192.168.1.162 \
  -e PRODUCT_MICRO_HOST=192.168.1.161 \
  -e PRODUCT_MICRO_PORT=5001 \
  gateway:ipvlan

echo ""
echo "IPvlan L2 network setup complete!"
echo "Containers are accessible at:"
echo "  - Gateway: http://192.168.1.162:5000"
echo "  - Product Micro: http://192.168.1.161:5001"
echo "  - MongoDB: 192.168.1.160:27017"
echo ""
echo "Test from another machine on the same network:"
echo "  curl http://192.168.1.162:5000/health"
