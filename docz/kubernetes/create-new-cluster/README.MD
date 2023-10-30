## Kubernetes Loadbalancer Certificate Update Procedure

1. Generate a base64 version of the public certificates -> first is the main folowed by the root cert/s:

    ```
    $Text = '-----BEGIN CERTIFICATE-----
    MIIGOTCCBSGgAwIBAgIQGpHmzoYLd
    jzELMAkGA1UEBhMCR0IxGzAZB..............
    -----END CERTIFICATE-----
    -----BEGIN CERTIFICATE-----
    MIIGOTCCBSGgAwIBAgIQGpHmzoYLd
    jzELMAkGA1UEBhMCR0IxGzA..............
    -----END CERTIFICATE-----
    '

    $base64 = [System.Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes($Text))
    $base64
    ```

2. Generate a base64 of the private key via powershell:

    ```
    $Text = '-----BEGIN RSA PRIVATE KEY-----
    MIIEowIBAAKCAQEAyN...................
    -----END RSA PRIVATE KEY-----
    '

    $base64 = [System.Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes($Text))
    $base64
    ```

3. Store the base64 in secret yaml file like so:
   
    ```yaml
    apiVersion: v1
    kind: Secret
    data:
      tls.crt: LS0tLS1CR............Cg==
      tls.key: LS0tLS1CRU....0tLS0tCg==
    metadata:
      name: easy4-cert
    type: kubernetes.io/tls
    ```

4. Set the correct conntext and update the secret by applying the yaml file:

    >k config set context k8s-int
    >
    >k apply -f pathToYamlStep3.yaml

5. Delete nginx pods one by one waiting first to start then delete the other

    `k get po`

    `k delete po nginx-ingress-ingress-nginx-controller-.....`

6. Check the site via browser and also [SSL Labs Test](https://www.ssllabs.com/ssltest) for **A+** grade.
