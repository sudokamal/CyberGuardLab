import socket
import sys
import json
import urllib.request

def scan_target(host, scan_id, callback_url):
    print(f"[*] Starting scan {scan_id} for target {host}...")
    
    # Common ports to check
    common_ports = {
        21: ("FTP", "High", "File Transfer Protocol (FTP) service detected. If unsecured, it could allow anonymous access or cleartext credentials transfer.", "Disable anonymous login, enforce FTPS (FTP over SSL), or block port 21 at the firewall."),
        22: ("SSH", "Info", "Secure Shell (SSH) service detected. Standard configuration is exposed.", "Enforce key-based authentication, change default port, and restrict access using fail2ban or a firewall."),
        23: ("Telnet", "Critical", "Telnet service detected. Telnet transmits data (including passwords) in cleartext, exposing it to sniffing attacks.", "Disable Telnet immediately and replace with SSH."),
        25: ("SMTP", "Low", "Simple Mail Transfer Protocol (SMTP) service detected.", "Ensure SMTP relaying is disabled to prevent spam abuse, and configure SPF, DKIM, and DMARC records."),
        80: ("HTTP", "Medium", "Plain HTTP service detected. Web traffic is sent in cleartext, exposing it to potential sniffing and MITM attacks.", "Enforce HTTPS redirect (port 443) and install a valid SSL/TLS certificate."),
        110: ("POP3", "Medium", "Post Office Protocol v3 (POP3) detected. Credentials and email content are transmitted in cleartext.", "Disable cleartext POP3 and enforce POP3S (port 995) or migrate to IMAPS."),
        143: ("IMAP", "Medium", "Internet Message Access Protocol (IMAP) detected. Session data and email contents are sent in cleartext.", "Disable cleartext IMAP and enforce IMAPS (port 993)."),
        443: ("HTTPS", "Info", "Secure HTTP (HTTPS) service detected.", "Ensure strong SSL/TLS cipher suites are enabled and weak protocols like SSLv3/TLS 1.0/1.1 are disabled."),
        445: ("SMB", "Critical", "Server Message Block (SMB) service detected. Exposing SMB directly increases vulnerability to worm-like exploits (e.g. EternalBlue).", "Disable SMBv1, restrict port 445 access to trusted IPs, and enforce SMB signing."),
        1433: ("MSSQL", "High", "Microsoft SQL Server database exposure. Open DB port makes the database vulnerable to brute force and targeted attacks.", "Restrict port access using a firewall and ensure strong password policies are enforced."),
        3306: ("MySQL", "High", "MySQL database exposure. Databases should not be directly reachable from external networks.", "Bind MySQL to localhost (127.0.0.1) or restrict access to specific whitelist IPs using firewall rules."),
        5432: ("PostgreSQL", "High", "PostgreSQL database exposure. Databases should not be directly exposed.", "Configure pg_hba.conf to only allow trusted connections, bind to localhost, and enforce strong passwords."),
        8080: ("HTTP-Alt", "Medium", "Alternative HTTP port detected (frequently used for development or admin portals).", "Ensure no sensitive administrative interfaces are exposed without authentication.")
    }
    
    findings = []
    
    for port, (service, severity, desc, remedy) in common_ports.items():
        s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        s.settimeout(1.0)
        result = s.connect_ex((host, port))
        if result == 0:
            print(f"[+] Found open port: {port} ({service})")
            findings.append({
                "title": f"Exposed Port: {port} ({service})",
                "severity": severity,
                "port": port,
                "protocol": "TCP",
                "description": desc,
                "remediation": remedy
            })
        s.close()
        
    # Prepare callback payload
    payload = {
        "scanId": int(scan_id),
        "status": "Completed",
        "findings": findings
    }
    
    print(f"[*] Scan completed. Reporting findings to backend: {callback_url}")
    
    # Use standard library urllib to send the JSON callback (avoids requiring third-party requests module)
    try:
        data = json.dumps(payload).encode('utf-8')
        req = urllib.request.Request(
            callback_url, 
            data=data, 
            headers={'Content-Type': 'application/json'}
        )
        with urllib.request.urlopen(req) as response:
            response_code = response.getcode()
            print(f"[*] Callback response status code: {response_code}")
    except Exception as e:
        print(f"[!] Failed to send callback to backend: {e}")

if __name__ == "__main__":
    if len(sys.argv) < 4:
        print("Usage: python3 scanner.py <target_host> <scan_id> <callback_url>")
        sys.exit(1)
        
    target_host = sys.argv[1]
    scan_id = sys.argv[2]
    callback_url = sys.argv[3]
    
    scan_target(target_host, scan_id, callback_url)
