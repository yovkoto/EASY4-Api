<?php
class Epos {
	var $filename;
	var $clientId;
	var $content;
	var $orderId;
	var $templates;

	var $dir = 'C:\\prj_data\\epos';

	public function __construct($clientId){
		$this->clientId = $clientId;

		$this->prepare();
	}

	public function runRequest($filename, $content) {
		$this->filename	= $filename;
		$this->content  = $content;

		$this->prepareRequest();
	}

	public function runResponse($content) {
		$this->getNextResponse();
	}

	private function prepare() {
		// pdf=1 - copy dummy
		// pdf=2 - pdf inside template
		$this->templates = array(
			"1"  => array( "answer" => '01.xml', "pdf"=> 2),	// vf print
			"57" => array( "answer" => '57.xml', "pdf"=> 0),	// dsl login

			"67" => array( "answer" => '67.xml', "pdf"=> 0),	// vf login customer
			"68" => array( "answer" => '68.xml', "pdf"=> 0),	// vf groupget
		);
	}

	private function checkClient() {
		$output =  $this->dir . '\\output\\' . $this->clientId ;
		$input  =  $this->dir . '\\input\\' . $this->clientId ;

		if(!file_exists($output)) {
			mkdir($output);
		}

		if(!file_exists($input)) {
			mkdir($input);
		}

		file_put_contents($input.'/'. $this->filename, $this->content);
	}

	private function prepareResponse() {
		$this->checkClient();
	}

	private function prepareRequest() {
		$this->checkClient();

		$this->getOrderId();

		$type = $this->getType();
		
		if(!array_key_exists($type, $this->templates)) {
			throw new Exception('Template '.$type.' not configured.');
		}

		$tpl = $this->templates[$type];

		$filename = __dir__ . '\\templates\\' . $tpl['answer'];
		$target   = $this->dir . '\\output\\' . $this->clientId . '\\ResponseRequest-'.$this->orderId.($tpl['pdf'] ? '.pdf' : '').'.xml';
		$response = file_get_contents($filename);

		$response = str_replace('$orderId', $this->orderId, $response);
		
		file_put_contents($target, $response);

		if($tpl['pdf'] == 1) {
			$source   = __dir__ . '\\templates\\dummy.pdf';
			$target   = $this->dir . '\\output\\' . $this->clientId . '\\'.$this->orderId.'.pdf';

			copy($source, $target);
		}
	}

	private function getOrderId() {
		$this->orderId = findTag($this->content, 'orderId');

		if($this->orderId == null) {
			$this->orderId = findTag($this->content, 'AuftragsId');

			if($this->orderId == null) {
				throw new Exception('Order not found');
			}
		}
	}

	private function getType() {
		/*
		12			11		   12 3
		23102909204999999999004057000
		*/

		return (int) substr($this->orderId, 24, 2);
		//return (int) substr($this->orderId, 24, 2);
	}

	private function getNextResponse() {
		$output =  $this->dir . '\\output\\' . $this->clientId ;

		$files = glob($output . '\\*.pdf');

		if(sizeof($files)) {
			usort($files, function($a, $b) {
				return filemtime($b) - filemtime($a);
			});	

			$this->pushResponse($files[0], true);

			return;
		}

		$files = glob($output . '\\*.xml');
		
		if(sizeof($files)) {
			usort($files, function($a, $b) {
				return filemtime($b) - filemtime($a);
			});	

			$this->pushResponse($files[0], false);

			return;
		}
	}

	private function pushResponse($file, $pdf) {
		if($pdf) {
			header('isPdfResponse: true');
			echo file_get_contents( $file );
		} else {
			echo file_get_contents( $file );
		}

		unlink($file);
	}
}
?>