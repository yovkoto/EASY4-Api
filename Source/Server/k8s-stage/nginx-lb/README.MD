# Ingress Deployment for Azure

```

helm upgrade --install nginx-ingress ingress-nginx/ingress-nginx `
--namespace easy4 `
--set controller.wildcardTLS.secret=easy4/easy4-cert `
--set controller.defaultTLS.secret=easy4/easy4-cert `
--set controller.service.externalTrafficPolicy=Local `
--set controller.replicaCount=2 `
--set controller.customTemplate.configMapName="nginx-ingress-ingress-nginx-controller" `
--set controller.customTemplate.configMapKey="custom-ingress-template" `
--set controller.nodeSelector."beta\.kubernetes\.io/os"=linux `
--set defaultBackend.nodeSelector."beta\.kubernetes\.io/os"=linux `
--set controller.admissionWebhooks.patch.nodeSelector."beta\.kubernetes\.io/os"=linux --version 4.0.19 `
--set controller.metrics.enabled=true `
--set controller.enableLatencyMetrics=true `
--set controller.metrics.serviceMonitor.enabled=true `
--set controller.metrics.serviceMonitor.additionalLabels.release="prometheus"

```

`k get ing`