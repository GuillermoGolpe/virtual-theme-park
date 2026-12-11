FROM node:22-alpine AS build

WORKDIR /app

RUN npm install -g @angular/cli@19
COPY ./package*.json ./
RUN npm install

COPY . .

RUN ng build --configuration=production

FROM nginx:alpine

COPY --from=build /app/dist/parque-tematico-virtual-front/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
