<?php
error_reporting(E_ERROR | E_PARSE);

$model = json_decode(file_get_contents('php://input'), true);

// Change these configuration options if needed, see above descriptions for info.
$enable_jsonp    = false;
$enable_native   = false;
$valid_url_regex = '/.*/';


$url = $model['url'];

$valid = false;
$version = "1.0.11";

if ( !$url ) {
	$contents = '{ "code": "400", "version": "'.$version.'", "detail": { "text": "url not specified"} }';
	$status = array( 'http_code' => 400 );
} else if ( !preg_match( $valid_url_regex, $url ) ) {
	$contents = '{ "code": "400", "version": "'.$version.'", "detail": { "text": "invalid url"} }';
	$status = array( 'http_code' => 'ERROR' );
} else {
	$valid = true;
  $ch = curl_init( $url );
  
  if ( strtolower($_SERVER['REQUEST_METHOD']) != 'get' ) {
    curl_setopt( $ch, CURLOPT_CUSTOMREQUEST, strtoupper($_SERVER['REQUEST_METHOD']));
    curl_setopt( $ch, CURLOPT_POSTFIELDS, json_encode($model['model']) );
  }
  

  if ( $model['send_cookies'] ) {
    $cookie = array();
    foreach ( $_COOKIE as $key => $value ) {
      $cookie[] = $key . '=' . $value;
    }
    if ( $model['send_session'] ) {
      $cookie[] = SID;
    }
    $cookie = implode( '; ', $cookie );
    
    curl_setopt( $ch, CURLOPT_COOKIE, $cookie );
  }
  
  curl_setopt( $ch, CURLOPT_FOLLOWLOCATION, true );
  curl_setopt( $ch, CURLOPT_HEADER, true );
  curl_setopt( $ch, CURLOPT_RETURNTRANSFER, true );
  curl_setopt( $ch, CURLOPT_SSL_VERIFYPEER, 0);
  
  curl_setopt( $ch, CURLOPT_USERAGENT, $_SERVER['HTTP_USER_AGENT'] );

	$headers = array();
	foreach($model['headers'] as $key => $value) {
		array_push($headers, "$key: $value");
	}
	curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);

  list( $header, $contents ) = preg_split( '/([\r\n][\r\n])\\1/', curl_exec( $ch ), 2 );

  $status = curl_getinfo( $ch );
  
  curl_close( $ch );
}

// Split header text into an array.
$header_text = preg_split( '/[\r\n]+/', $header );


//if ( ! headers_sent() ) {
  foreach (headers_list() as $header)
    header_remove($header);
//}

//ob_clean();

header("Version: $version");

if(!$valid) {
	header("Content-type: application/json");
} else {
	foreach($header_text as $s) {
		header($s);
	}
}

ob_clean();

http_response_code($status['http_code']);

print_r($contents);

exit;
?>