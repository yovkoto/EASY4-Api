<?php
// Report simple running errors
error_reporting(E_ERROR);

include('helper.php');
include('epos.php');

if($_SERVER['REQUEST_METHOD'] == 'POST') {
	$client = $_POST['formUserId'];
}

$epos = new Epos($client);

// for test
/*
$filename = 'request-'.gmdate('YMdHis').'.xml'; 
$contents = $_POST['test']; 
*/
// for real calls

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
	$filename = $_FILES["formXmlFile"]['name'];
	$contents = binaryToString( file_get_contents( $_FILES['formXmlFile']['tmp_name'] ));
}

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
		} else if ($contents != null) {
			$epos->runRequest($filename, $contents);
		} 
	} else {
		echo 'epos.mock version 1.0 (sm-20231124: initial)';
		echo '<br>Templates configured:';
		foreach($epos->templates as $k=>$v) {
			echo '<li>['.$k.'] = '.$v['answer'].' ('.$v['pdf'].')</li>';
		}
	}
} catch (Exception $e) {
	ob_clean();
	header('Content-Type: application/json');
	http_response_code(500);
    echo '{"message:" "' . $e->getMessage()  .'"}';
}

?>