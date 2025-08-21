# Use the official Node.js 22 image as the base image
FROM node:24 AS frontend

# Set the working directory inside the container
WORKDIR /app

# Copy and install dependencies
COPY package*.json ./

# Optional: Clear npm cache for clean installations (solve dependency issues)
RUN npm cache clean --force

# Install dependencies; use --frozen-lockfile if you have package-lock.json
RUN npm install

# Copy the remaining application source files
COPY . .

# Fix file permissions inside the container (optional, if necessary)
RUN chmod -R 755 /app

# Expose the default Vite development server port (5173)
EXPOSE 5173

# Start the Vite dev server
CMD ["npm", "run", "dev"]
