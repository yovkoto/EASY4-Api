<?php
// Report simple running errors
error_reporting(E_ERROR);

include('helper.php');
include('epos.php');

if($_SERVER['REQUEST_METHOD'] == 'POST') {
	$client = $_POST['formUserId'];
}

$epos = new Epos($client);

// 2024-02-15 sm: simulate epos constipatiion.
if($client == '4086009906331-0012') {
	return;
}

// for test
/*
$filename = 'request-'.gmdate('YMdHis').'.xml'; 
$contents = $_POST['test']; 
*/
// for real calls
/**/
$filename = $_FILES["formXmlFile"]['name'];
$contents = binaryToString( file_get_contents( $_FILES['formXmlFile']['tmp_name'] ));

// for dev
/*
$filename = 'ResponseRequest.xml';
*/
try {
	if($filename) {
		if ($filename == 'AcknowledeXmlFile.xml') {
			// do nothing
		} else if ($filename == 'ResponseRequest.xml') {
			$epos->runResponse($contents);
		} else {
			$epos->runRequest($filename, $contents);
		}
	}
} catch (Exception $e) {
	ob_clean();
	header('Content-Type: application/json');
	http_response_code(500);
    echo '{"message:" "' . $e->getMessage()  .'"}';
}

?>